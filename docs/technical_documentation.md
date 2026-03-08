# Technical Documentation: Single Sign-On (SSO) Platform

## 1. Architectural Principles

This project implements a centralized authentication platform designed to handle multiple client applications (Service Providers). It strictly follows **Clean Architecture** and **Single Responsibility** principles, specifically through the implementation of the **Strategy Pattern** for external authentication.

### Core Components
- **Identity Provider (IdP)**: The Auth Server (Port 7117) serving as the source of truth for user identities.
- **Resource Server**: A separate API (Port 7118) representing the "Protected Resource" that validates JWTs.
- **OIDC Server**: OpenIddict handles the OpenID Connect handshake, issuing unencrypted Access Tokens for cross-server compatibility.
- **Strategy Layer**: Decouples external entities (Google, GitHub) from core auth logic via the Strategy Pattern.

## 2. Authentication Flow (The "Handshake")

The system uses a unique hybrid flow that bridges standard ASP.NET External Schemes with a formal OIDC Authorization Code Flow.

1.  **Initiation**: Angular app redirects to `/api/account/login/{provider}`.
2.  **External Challenge**: Backend challenges the external provider (e.g., Google).
3.  **Callback**: External provider redirects balance to `AccountController.ExternalLoginCallback`.
4.  **Local SignIn**: User is signed into the Backend session.
5.  **OIDC Authorization**: Backend immediately redirects to the OIDC `connect/authorize` endpoint.
6.  **Code Issuance**: OpenIddict validates the session and redirects to Angular with a `code`.
7.  **Token Exchange**: Angular exchanges the `code` for a JWT via the `connect/token` endpoint.

## 3. Provider Strategy Pattern

The `Authentication/Providers` namespace contains the heart of the extensibility logic.

### `IExternalAuthProvider`
```csharp
public interface IExternalAuthProvider
{
    string ProviderName { get; }
    AuthenticationProperties ConfigureProperties(string redirectUrl);
}
```

### Adding a New Provider (e.g., Apple)
To add a new provider, you only need to:
1.  Implement `IExternalAuthProvider`.
2.  Add the provider's specific configuration in `Program.cs` (`.AddApple()`).
3.  Register your implementation in the DI container.

The `AccountController` requires zero modifications to support the new provider.

## 4. Security Considerations

- **Secure Tokens**: Tokens are signed using development certificates. **Token Encryption is disabled** to allow the Resource Server to validate JWTs locally using the Auth Server's public keys.
- **Backchannel Security**: In development, the Resource Server uses a `BackchannelHttpHandler` to bypass SSL verification for the local `7117` authority.
- **CORS Policy**: Strictly limited to trusted origins (e.g., `localhost:4200`).
- **Data Protection**: `SameSite=None` and `Secure=Always` policies ensure cookies work across external login redirects.
- **PKCE**: Enabled for the Angular client to prevent authorization code injection.

## 5. Database Schema

The system uses SQL Server with two main clusters of tables:
1.  **ASP.NET Identity**: `AspNetUsers`, `AspNetRoles`, `AspNetUserLogins` (stores external account links).
2.  **OpenIddict**: `OpenIddictApplications` (stores OIDC client registration), `OpenIddictAuthorizations`, `OpenIddictScopes`, `OpenIddictTokens`.

## 6. Frontend Integration

The Angular `AuthService` manages the state using `BehaviorSubject<any>`.
- **Persistence**: Tokens and profile info are stored in `localStorage`.
- **Resource Access**: The client sends the Bearer token to the Resource Server's `7118` port.
- **Session Verification**: `checkAuth()` verifies the local session against the Auth Server on every app load.
