using GestionSolicitudes.Api.Data;
using GestionSolicitudes.Api.Middlewares;
using GestionSolicitudes.Api.Models;
using GestionSolicitudes.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddScoped<ISolicitudService, SolicitudService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey) && !builder.Environment.IsEnvironment("Testing"))
    throw new InvalidOperationException("No se encontró la clave de configuración JWT.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        if (!string.IsNullOrWhiteSpace(jwtKey))
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30),
                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role
            };

            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var principal = context.Principal;
                    var userIdValue = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                    var sessionValue = principal?.FindFirstValue("sid");

                    if (!int.TryParse(userIdValue, out var userId) ||
                        !Guid.TryParse(sessionValue, out var sessionId))
                    {
                        context.Fail("El token no contiene una identidad de sesión válida.");
                        return;
                    }

                    var db = context.HttpContext.RequestServices
                        .GetRequiredService<ApplicationDbContext>();

                    var usuario = await db.Usuarios
                        .AsNoTracking()
                        .FirstOrDefaultAsync(u => u.Id == userId);

                    var sesionActiva = await db.RefreshTokens
                        .AsNoTracking()
                        .AnyAsync(t =>
                            t.UsuarioId == userId &&
                            t.SessionId == sessionId &&
                            t.RevokedAt == null &&
                            t.ExpiresAt > DateTime.UtcNow);

                    if (usuario == null || !sesionActiva)
                    {
                        context.Fail("La cuenta o la sesión ya no está activa.");
                        return;
                    }

                    var identity = principal!.Identity as ClaimsIdentity;
                    if (identity != null)
                    {
                        foreach (var claim in identity.FindAll(ClaimTypes.Role).ToList())
                            identity.RemoveClaim(claim);

                        identity.AddClaim(new Claim(ClaimTypes.Role, usuario.Rol));
                        identity.RemoveClaim(identity.FindFirst(ClaimTypes.Name)!);
                        identity.AddClaim(new Claim(ClaimTypes.Name, usuario.Nombre));

                        var emailClaim = identity.FindFirst(ClaimTypes.Email);
                        if (emailClaim != null)
                            identity.RemoveClaim(emailClaim);
                        identity.AddClaim(new Claim(ClaimTypes.Email, usuario.Email));
                    }
                }
            };
        }
    });

builder.Services.AddAuthorization();
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    var archivoXml = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var rutaXml = Path.Combine(AppContext.BaseDirectory, archivoXml);
    options.IncludeXmlComments(rutaXml);

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Introduce tu token JWT."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
