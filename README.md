# Single Sign-On (SSO) System

A production-grade Single Sign-On (SSO) solution built with **ASP.NET Core 10** and **Angular (Latest LTS)**. This system supports multiple external authentication providers and includes a protected **Resource Server** demonstrating secure token-based access.

## 🚀 Features

- **Centralized Authentication Server**: A dedicated OIDC server (Port 7117) serving multiple clients.
- **Resource Server Integration**: A separate protected API (Port 7118) that validates JWTs issued by the Auth Server.
- **OIDC Standards**: Implements OpenID Connect using OpenIddict with unencrypted JWTs for easy cross-server validation.
- **External Providers**: Support for Google and GitHub using a **Provider Strategy Pattern**.
- **Angular Dashboard**: Modern frontend that logs in via SSO and fetches secure data from the Resource Server.
- **Security Best Practices**: SameSite cookie policies, PKCE configurations, and HTTPS-first design.

## 🛠️ Technology Stack

- **Auth Server**: ASP.NET Core 10, OpenIddict, ASP.NET Identity, SQL Server.
- **Resource Server**: ASP.NET Core 10, JWT Bearer Authentication.
- **Frontend**: Angular 19+, TypeScript, Vanilla CSS.

## 📖 Architecture Overview

The system uses a **Provider Strategy Pattern** for flexible logins and standard OIDC for resource protection.

```mermaid
sequenceDiagram
    participant C as Angular Client (4200)
    participant AS as Auth Server (7117)
    participant RS as Resource Server (7118)
    participant G as Google SSO

    C->>AS: 1. Login Request
    AS->>G: 2. External Challenge
    G-->>AS: 3. Success (ID/Email)
    AS-->>C: 4. Auth Code (via Redirect)
    C->>AS: 5. Exchange Code for JWT
    AS-->>C: 6. Access Token issued
    C->>RS: 7. Request Data (Bearer JWT)
    RS->>AS: 8. Validate Token (Discovery/Keys)
    RS-->>C: 9. Secure Data returned
```

## ⚙️ Setup Instructions

### 1. Configuration
Update `appsettings.json` in `SingleSignOn.Api` with your Google/GitHub ClientIds and Secrets.

### 2. Run the Applications

**Run Auth Server:**
```bash
cd SingleSignOn.Api
dotnet run --launch-profile https
```

**Run Resource Server:**
```bash
cd SingleSignOn.ResourceServer
dotnet run --launch-profile https
```

**Run Frontend:**
```bash
cd SingleSignOn.Client
npm start
```

Open `http://localhost:4200` to access the application.

## 📄 Documentation
- [End-to-End Walkthrough](.brain/token_journey_walkthrough.md)
- [Detailed Technical Documentation](.brain/technical_documentation.md)
