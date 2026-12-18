# Session Management and Refresh Tokens

This document describes the session management and refresh token implementation in GestionSolicitudes.Api.

## Features

- Cryptographically secure refresh tokens with 512 bits of entropy.
- SHA-256 hashing for refresh token storage in PostgreSQL.
- Refresh token rotation on every successful renewal.
- Reuse detection: attempting to reuse a revoked refresh token revokes the entire session family.
- Session revocation through logout.
- JWT access tokens include a `sid` claim to identify the associated session.
- Database validation of the user's current status, role, and session on authenticated requests.
- Concurrency control to prevent multiple successful rotations of the same refresh token.

## Configuration

The following settings must be configured using .NET User Secrets or an appropriate secure configuration provider:

| Setting | Description |
|---|---|
| `Jwt:Key` | JWT signing key |
| `Jwt:Issuer` | Token issuer |
| `Jwt:Audience` | Token audience |
| `Jwt:ExpirationMinutes` | Access token lifetime (60 minutes) |
| `Jwt:RefreshTokenExpirationDays` | Refresh token lifetime (7 days) |

Do not store credentials or signing keys in `appsettings.json` or commit them to source control.

## Database Migration

The refresh token implementation requires a database migration.

Using the Visual Studio Package Manager Console, with `GestionSolicitudes.Api` selected as the default project:

```powershell
Add-Migration AddRefreshTokens
Update-Database
```

Alternatively, from the solution directory:

```powershell
dotnet ef migrations add AddRefreshTokens --project .\GestionSolicitudes.Api
dotnet ef database update --project .\GestionSolicitudes.Api
```

## API Endpoints

### Login

`POST /api/Auth/login`

Authenticates a user and returns:

- Access JWT.
- Refresh token.
- Refresh token expiration date.
- User information.

### Refresh Token

`POST /api/Auth/refresh`

Request:

```json
{
  "refreshToken": "your-refresh-token"
}
```

Returns a new access JWT and a new refresh token. The previous refresh token is invalidated.

### Logout

`POST /api/Auth/logout`

Request:

```json
{
  "refreshToken": "your-refresh-token"
}
```

Revokes the associated session family and returns HTTP 204 when successful.

## Security Considerations

- Refresh tokens must never be stored in plain text on the server.
- Clients must replace the previous refresh token after every successful renewal.
- Tokens must not be written to application logs.
- Revoked refresh tokens cannot be reused to obtain new access tokens.
- Access token validation checks the current user status, role, and session validity.

## Validation

The implementation was built and tested locally.

- Database migration `AddRefreshTokens` was generated and applied successfully.
- The automated test suite completed with **30 passing tests**.
- No failing tests were reported during validation.