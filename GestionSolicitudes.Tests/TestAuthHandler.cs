using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GestionSolicitudes.Tests
{
    public class TestAuthHandler
        : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SchemeName = "Test";
        public const string Token = "token-de-prueba";

        public TestAuthHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var authorization = Request.Headers.Authorization.ToString();

            if (authorization != $"Bearer {Token}")
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var rol = Request.Headers["X-Test-Role"].ToString();

            if (string.IsNullOrWhiteSpace(rol))
            {
                rol = "Usuario";
            }

            if (rol != "Usuario" && rol != "Administrador")
            {
                return Task.FromResult(
                    AuthenticateResult.Fail("Rol de prueba no válido."));
            }

            var usuarioIdTexto =
                Request.Headers["X-Test-UserId"].ToString();

            if (string.IsNullOrWhiteSpace(usuarioIdTexto))
            {
                usuarioIdTexto = "1";
            }

            if (!int.TryParse(usuarioIdTexto, out var usuarioId)
                || usuarioId <= 0)
            {
                return Task.FromResult(
                    AuthenticateResult.Fail("Identificador de prueba no válido."));
            }

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuarioId.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    $"Usuario de prueba {usuarioId}"),

                new Claim(ClaimTypes.Role, rol)
            };

            var identity = new ClaimsIdentity(claims, SchemeName);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, SchemeName);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
