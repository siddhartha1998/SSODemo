# Token Journey: End-to-End OIDC Flow Walkthrough

This document explains how your Angular application interacts with the **Centralized Authentication Server** to obtain a token and then uses that token to access the **Resource Server**.

## 🏗️ System Components

1.  **Client (Angular App)**: `http://localhost:4200`
2.  **Authentication Server (Auth Server)**: `https://localhost:7117`
3.  **Resource Server (API)**: `https://localhost:7118`

---

## 🔄 The Flow Step-by-Step

### 1. Authentication Request
When the user clicks "Login with Google", the Angular app redirects to the Auth Server:
- **URL**: `https://localhost:7117/connect/authorize`
- **Params**:
    - `client_id=angular-client`
    - `response_type=code` (We want an authorization code)
    - `scope=openid profile email api` (**`api`** is our resource scope)
    - `redirect_uri=http://localhost:4200/callback`

### 2. User Authentication (Google)
The Auth Server challenges the user with Google. Upon success, the user returns to the Auth Server with proof of identity.

### 3. Granting Authorization
The Auth Server (via OpenIddict) verifies the user is logged in. It then generates an **Authorization Code** and redirects the user back to Angular:
- **Redirect URL**: `http://localhost:4200/callback?code=AUTH_CODE_HERE`

### 4. Token Exchange
The Angular app (in `CallbackComponent`) extracts the `code` and sends it back to the Auth Server's token endpoint:
- **Endpoint**: `https://localhost:7117/connect/token`
- **Method**: `POST`
- **Payload**: Includes the `code`, `client_id`, and `client_secret`.
- **Response**: A JSON object containing:
    - `access_token`: The JWT used for API calls.
    - `id_token`: Information about the user.
    - `expires_in`: Token lifetime.

### 5. Accessing Protected Resources
The Angular app now has the `access_token`. When it needs data from the **Resource Server**, it includes the token in the Headers:
- **Endpoint**: `https://localhost:7118/api/SecureData`
- **Header**: `Authorization: Bearer YOUR_ACCESS_TOKEN`

### 6. Token Validation
The Resource Server receives the request. Instead of checking its own database, it validates the token's signature and claims:
- **Validation**: It checks `Authority` (`https://localhost:7117`) to verify the issuer.
- **Audience Check**: It ensures the token was intended for `resource_server`.
- **Outcome**: If valid, the Resource Server returns the protected data (e.g., "This is secure data!").

---

## 🗺️ Visual Flow

```mermaid
sequenceDiagram
    participant User
    participant Angular as Client (localhost:4200)
    participant Auth as Auth Server (localhost:7117)
    participant Resource as Resource Server (localhost:7118)

    User->>Angular: Click "Login"
    Angular->>Auth: Redirect to /connect/authorize
    Auth->>User: Login with Google
    User->>Auth: Success
    Auth->>Angular: Redirect to /callback?code=XYZ
    Angular->>Auth: POST /connect/token (code XYZ)
    Auth->>Angular: JSON (access_token, id_token)
    
    Note over Angular,Resource: Accessing Data
    Angular->>Resource: GET /api/SecureData (Header: Bearer JWT)
    Resource->>Auth: Validate JWT (Metadata/Keys)
    Auth-->>Resource: Token Valid
    Resource->>Angular: 200 OK (Secure Data)
```
