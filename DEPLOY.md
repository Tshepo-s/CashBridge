# Deploying CashBridge on Render (free tier)

Two Render **Web Services** are created from this one repo, both using Docker:

| Service | Dockerfile | Purpose |
|---|---|---|
| `cashbridge-api` | `Dockerfile.api` | REST API (Firebase Auth + Firestore) |
| `cashbridge-web` | `Dockerfile.web` | MVC website (the public link) |

## cashbridge-api environment variables
| Key | Value |
|---|---|
| `Firebase__WebApiKey` | Firebase Web API key |
| `Voucher__PinPepper` | random string, 32+ characters |
| `Firebase__ServiceAccountPath` | `/etc/secrets/firebase-service-account.json` |

Plus a **Secret File** named `firebase-service-account.json` containing the service-account JSON.

## cashbridge-web environment variables
| Key | Value |
|---|---|
| `Api__BaseUrl` | `https://<your-api-service>.onrender.com/` (trailing slash) |

No secrets are committed to this repository.

## Test access
(Fill in before submitting.)

| Role | Email | Password |
|---|---|---|
| Agent (shop) | _fill in_ | _fill in_ |

Note: free Render services sleep after ~15 min idle; the first request can take up to ~1 minute.
