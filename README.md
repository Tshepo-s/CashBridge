# CashBridge MVC + Web API

CashBridge is a South African cash-to-bank prototype built with ASP.NET Core MVC (Razor Views), ASP.NET Core Web API, Firebase Authentication and Cloud Firestore.

## Important banking limitation

Direct deposits use a Mock Bank Service. The API writes a `DIRECT` transaction with `COMPLETED` status, but it does not contact FNB, Standard Bank, Capitec, Nedbank or Absa and does not move or settle money. Do not accept customer cash on the representation that a bank account has been credited. A real product needs a regulated payment partner, appropriate licensing/compliance review, fraud controls and reconciliation.

## Credential handling

The previously supplied project archive contained a Firebase service-account private key in both the source tree and compiled output, and a Firebase Web API key in `appsettings.json`. Treat the service-account key as compromised: delete/revoke that key in Google Cloud IAM, generate a replacement, and use only the replacement locally. Restrict the Firebase Web API key to the APIs it needs, especially Identity Toolkit API. The repaired source archive contains neither credential.

## Architecture

- `src/CashBridge.Web`: MVC pages, Razor Views, responsive CSS and server-side session.
- `src/CashBridge.Api`: REST endpoints, Firebase ID-token verification, role checks, validation and Firestore operations.
- Firebase Authentication: email/password registration and login.
- Cloud Firestore: `users`, `transactions`, `vouchers`.

MVC calls the API over HTTP. MVC does not access Firestore directly. API requests from the MVC server include the Firebase ID token as a Bearer token.

## Requirements

- .NET 9 SDK
- Firebase project
- Firebase Authentication Email/Password provider enabled
- Cloud Firestore database
- Firebase Web API key
- Firebase service-account JSON file

## 1. Configure Firebase

1. Create a project at https://console.firebase.google.com/.
2. Enable Authentication → Sign-in method → Email/Password.
3. Create a Cloud Firestore database.
4. In Project settings → General, register a Web app and copy the Web API key.
5. In Project settings → Service accounts, generate a new private key JSON. Keep this file private.
6. Save the newly generated file as `src/CashBridge.Api/firebase-service-account.json`. This file is intentionally excluded from the repository.
7. Set the API key and voucher PIN pepper using .NET User Secrets from the solution root:

```powershell
dotnet user-secrets set "Firebase:WebApiKey" "YOUR_FIREBASE_WEB_API_KEY" --project src/CashBridge.Api
dotnet user-secrets set "Voucher:PinPepper" "YOUR_RANDOM_SECRET_AT_LEAST_32_CHARACTERS" --project src/CashBridge.Api
```

The Firebase Project ID is kept in `appsettings.json`; the Web API key, service-account JSON and PIN pepper are not. Generate the PIN pepper with:

```powershell
$pepper = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
dotnet user-secrets set "Voucher:PinPepper" "$pepper" --project src/CashBridge.Api
```

For deployment, use the hosting provider's secret/environment-variable settings and a protected service-account secret file. Never commit credentials or place them in `wwwroot`.

## 2. Start both projects

Open a terminal in the folder containing `CashBridge.sln`.

Trust the local HTTPS development certificate if required:

```powershell
dotnet dev-certs https --trust
```

Restore packages:

```powershell
dotnet restore
```

Terminal 1; start the API:

```powershell
dotnet run --project src/CashBridge.Api
```

The API listens on `https://localhost:7101`; Swagger is at `https://localhost:7101/swagger`.

Terminal 2; start MVC:

```powershell
dotnet run --project src/CashBridge.Web
```

Open `https://localhost:7201`. If you change the API port, update `Api:BaseUrl` in `src/CashBridge.Web/appsettings.json`.

## 3. Create an agent account

1. Register through the MVC site. All public registrations are assigned `CUSTOMER`.
2. Open Firestore → `users`.
3. Find the document whose ID matches the user's Firebase Authentication UID.
4. Change `role` from `CUSTOMER` to `AGENT`; set `shopName`.
5. Sign out and sign in again.

The public registration form cannot assign AGENT privileges. Do not add an unrestricted role-update endpoint; build a protected administrator workflow before production.

## 4. API endpoints

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/auth/register` | Public |
| POST | `/api/auth/login` | Public |
| GET | `/api/agent/profile` | Agent |
| GET | `/api/agent/dashboard` | Agent |
| POST | `/api/agent/deposits` | Agent |
| GET | `/api/agent/transactions` | Agent |
| POST | `/api/vouchers` | Agent |
| POST | `/api/vouchers/redeem` | Agent |

The API verifies Firebase ID tokens with Firebase Admin and checks `users/{uid}.role == AGENT` for agent operations.

## 5. Firestore collections

`users/{uid}`: `name`, `role`, `phone`, `shopName`, `email`, `createdAt`.

`transactions/{transactionId}`: `type`, `amount`, `senderName`, `receiverName`, `receiverBank`, `receiverAccount`, `status`, `createdAt`, `agentId`, `agentName`, `commission`, `voucherCode`, `bankService`, `simulated`.

`vouchers/{code}`: `code`, `pinHash`, `amount`, `senderName`, `status`, `createdAt`, `redeemedAt`, `agentId`, `agentName`, `commission`, `recipientIdLast4`, `redeemedByAgentId`.

Voucher PINs are stored as HMAC hashes. Redemption uses a Firestore transaction, so two simultaneous redemption requests cannot both change an active voucher to redeemed. The full ID number is not stored; only its final four digits are retained.

## 7. Local verification

1. Set `Firebase:WebApiKey` and `Voucher:PinPepper` with the commands above, and place the replacement service-account JSON at the documented path.
2. Run `dotnet restore` and `dotnet build` from the solution root.
3. Start the API with `dotnet run --project src/CashBridge.Api`; confirm `https://localhost:7101/swagger` opens.
4. In Swagger, call `POST /api/auth/register` with a new test email. Confirm the account appears under Firebase Authentication → Users and that `users/{uid}` appears in Firestore.
5. Start MVC with `dotnet run --project src/CashBridge.Web`; open `https://localhost:7201` and register a separate test agent account.
6. In Firestore, change only that test account's `users/{uid}.role` to `AGENT`, set `shopName`, sign out of MVC, and sign in again.
7. In the agent dashboard, submit a simulated direct deposit using fictional recipient details. Confirm a `DIRECT` record appears in `transactions`.
8. Create a voucher; record the displayed code and PIN. Confirm a `vouchers/{code}` document appears and its `pinHash` does not contain the PIN.
9. Redeem the voucher once using synthetic test data. Confirm the voucher status becomes `REDEEMED` and a `VOUCHER_REDEMPTION` transaction appears. Try redeeming it again; the API should reject it.
10. Open transaction history and test search by the full synthetic account number, voucher code and recipient name.

Use fictional data only. The direct-deposit workflow is simulated and must not be used to represent a real bank credit.

## 8. Production requirements

- Firebase Admin SDK bypasses Firestore Security Rules. This API therefore performs authorization itself. Never expose the service-account key.
- Add rate limiting for login and voucher PIN attempts, voucher expiry, audit logs, monitoring, backup/recovery and a controlled admin/agent onboarding process.
- Configure secure session cookies, HTTPS-only deployment and distributed session storage for multiple MVC instances. Keep CSRF protection enabled on MVC forms.
- Add proper South African ID checksum validation and establish a lawful purpose and retention policy before processing identity data.
- The commission is a calculation only; no commission is settled.
- Real transfers require a regulated payment partner. Firebase alone cannot initiate interbank transfers.
