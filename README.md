# CashBridge

**Send cash to any bank account through a local shop, even when the sender has no money in a bank account.**

🔗 **Live app:** https://cashbridge-gv0l.onrender.com
> The app runs on Render's free tier. If it has been idle, the first page can take up to about a minute to load. Please wait and refresh once.

## The problem

Earlier this year my father was holding R200 in cash but had no money in his bank account. He needed to send money to someone, but he could not, because he was standing near an FNB ATM and the person who needed the money banks with Standard Bank. An ATM can only deposit into an account at the same bank. Cash in hand therefore could not become a payment, and I missed out on a learnership/internship opportunity because of it.

The gap is simple: **people who hold cash but have no bank balance have no easy way to move that cash to someone at a different bank.** This affects anyone who is paid in cash, is between paydays, or lives near the "wrong" bank's ATM.

## The solution

CashBridge turns a local shop into a cash-to-bank bridge. The customer hands cash to a shop agent, and the agent uses CashBridge in one of two ways:

1. **Direct deposit:** the agent enters the receiver's name, bank and account number, and the deposit is recorded against that account.
2. **Voucher:** the agent creates a voucher with a code and a one-time PIN. The customer gives the code and PIN to the receiver, and any CashBridge agent can redeem it. A voucher can be redeemed only once.

Shops earn a small commission on each transaction, which gives them a reason to offer the service.

## Test access

| Role | Email | Password |
|---|---|---|
| Shop agent | [your test email] | [your test password] |

Registering a new account on the site also creates an agent account. All data in the app is made-up test data.

**Suggested walkthrough for reviewers:**
1. Log in with the agent account.
2. Open **Dashboard** to see today's totals.
3. Make a **Deposit** with a fictional receiver.
4. **Create a voucher** and note the code and PIN.
5. **Redeem the voucher** with the code and PIN. Redeeming it a second time is rejected.
6. Open **History** and search by receiver name or voucher code.

## Important limitation (honest note)

Direct deposits use a **mock bank service**. The app records the deposit as completed, but it does **not** contact FNB, Standard Bank, Capitec, Nedbank or Absa and does not move real money. A real product needs a regulated payment partner, licensing, fraud controls and reconciliation. Commission is calculated only, not paid out.

## How it is built

- **ASP.NET Core MVC (.NET 9)**: the website agents use (`src/CashBridge.Web`)
- **ASP.NET Core Web API (.NET 9)**: validation, role checks and business logic (`src/CashBridge.Api`)
- **Firebase Authentication**: email/password login
- **Cloud Firestore**: `users`, `transactions` and `vouchers` collections
- **Render (free tier)**: two Docker web services, one for the API and one for the website

The website never touches the database directly. It sends the user's Firebase token to the API, and the API checks the token and the user's role before doing anything.

### Security choices
- Voucher PINs are stored only as HMAC hashes, never in plain text.
- Voucher redemption uses a Firestore transaction, so two simultaneous requests cannot redeem the same voucher.
- Only the last four digits of the recipient's ID are kept.
- Secrets (Firebase key, API key, PIN pepper) live in Render environment variables and secret files. None are in this repository.
- Only made-up test data is used.

## Run it locally

Requirements: .NET 9 SDK, a Firebase project with Email/Password sign-in and Firestore enabled.

1. Generate a service-account key in Firebase and save it as `src/CashBridge.Api/firebase-service-account.json` (it is git-ignored).
2. Set the secrets from the repo root:
   ```powershell
   dotnet user-secrets set "Firebase:WebApiKey" "YOUR_KEY" --project src/CashBridge.Api
   dotnet user-secrets set "Voucher:PinPepper" "RANDOM_32+_CHARACTERS" --project src/CashBridge.Api
   ```
3. Start the API: `dotnet run --project src/CashBridge.Api` (https://localhost:7101)
4. Start the website: `dotnet run --project src/CashBridge.Web` (https://localhost:7201)

## Deployment (Render)

See [DEPLOY.md](DEPLOY.md). Two Docker web services are built from this repo (`Dockerfile.api` and `Dockerfile.web`). The website's `Api__BaseUrl` setting points to the API's public URL.

## API endpoints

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

## What I would build next
- Integrate a regulated payment partner so deposits really settle
- Voucher expiry and limits on wrong PIN attempts
- A controlled onboarding flow for new shop agents, with an admin role
- A customer view so receivers can check a voucher's status
- SMS notifications to the sender and receiver
- Audit logs and monitoring
