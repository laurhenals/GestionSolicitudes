# Implementación de sesiones y refresh tokens

Este paquete contiene los archivos fuente para agregar sesiones con refresh tokens rotativos.

## Cambios incluidos

- Refresh tokens aleatorios de 512 bits; en PostgreSQL solo se guarda SHA-256.
- Rotación en cada renovación.
- Detección de reutilización de un refresh token revocado y revocación de la familia de sesión.
- Cierre de sesión por familia.
- JWT con claim `sid`; cada solicitud JWT consulta usuario, rol y sesión vigente en PostgreSQL.
- Control de concurrencia para evitar dos rotaciones exitosas del mismo token.

## Antes de aplicar

1. Haz una copia de seguridad del proyecto.
2. Sustituye los archivos del paquete respetando las rutas.
3. Conserva `appsettings.json` sin secretos.
4. En User Secrets, configura:
   - `Jwt:Key` (la clave actual)
   - `Jwt:Issuer` (el emisor actual)
   - `Jwt:Audience` (la audiencia actual)
   - `Jwt:ExpirationMinutes` = `60`
   - `Jwt:RefreshTokenExpirationDays` = `7`

## Crear y aplicar la migración

Desde la Consola del Administrador de paquetes de Visual Studio, con `GestionSolicitudes.Api` como proyecto predeterminado:

```powershell
Add-Migration AddRefreshTokens
Update-Database
```

O desde PowerShell en la carpeta de la solución:

```powershell
dotnet ef migrations add AddRefreshTokens --project .\GestionSolicitudes.Api
dotnet ef database update --project .\GestionSolicitudes.Api
```

No escribas manualmente el snapshot ni la migración: EF Core debe generarlos desde el modelo.

## Endpoints

- `POST /api/Auth/login`: devuelve `token`, `refreshToken`, `refreshTokenExpiresAt` y usuario.
- `POST /api/Auth/refresh`: recibe `{ "refreshToken": "..." }`; devuelve nuevo JWT y nuevo refresh token.
- `POST /api/Auth/logout`: recibe `{ "refreshToken": "..." }`; revoca toda la sesión y devuelve 204.

El cliente debe reemplazar el refresh token antiguo después de cada renovación. No debe registrarlo en logs ni almacenarlo en texto plano en un entorno público.

## Importante

Los archivos del paquete fueron preparados a partir de los archivos compartidos. En este entorno no está instalado el SDK de .NET, por lo que no fue posible ejecutar `dotnet build`, las pruebas ni generar la migración. Ejecuta la compilación y las pruebas localmente antes de considerar el cambio validado o publicarlo.
