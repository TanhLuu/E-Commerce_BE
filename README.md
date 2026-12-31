# E-Commerce API

Backend of an online shop: catalogue, cart, checkout, PayOS payments, reviews, and live chat
between customers and staff. Built with ASP.NET Core 8, EF Core, PostgreSQL, and SignalR.

The web client is in [E-Commerce-FE](https://github.com/TanhLuu/E-Commerce-FE).

## Architecture

| Project | Contents |
| --- | --- |
| `E-Commerce.Domain` | Entities, enums, repository interfaces |
| `E-Commerce.Application` | Use cases as MediatR commands and queries, FluentValidation rules |
| `E-Commerce.Infrastructure` | EF Core, PayOS, email, encryption, background jobs |
| `E-Commerce.Presentation` | Controllers, SignalR hub, authentication, error handling |

## Design decisions

- **Stock cannot be oversold.** Checkout takes stock with one conditional `UPDATE`, inside the
  transaction that creates the order.
- **An order is cancelled once.** Customers, staff, and the expiry job all use
  `OrderPaymentService`, which locks the order row, asks PayOS whether the money already arrived,
  and only then returns the items to stock.
- **PayOS decides whether an order is paid.** The browser redirect is never trusted: the API asks
  PayOS or verifies the signature of its webhook.
- **Tokens.** Access tokens live 5 minutes. Refresh tokens are rotated on every use, and only
  their SHA-256 hash is stored. Password reset tokens are a separate type.
- **Personal data.** Names and emails are encrypted with AES-256. Email uses a fixed IV so that it
  can be searched, which means that equal emails give equal ciphertext.

## Run with Docker

```bash
cp .env.example .env   # then fill in the required values
docker compose up --build
```

To use the published image `ghcr.io/tanhluu/e-commerce-api` instead of building it:

```bash
docker compose pull
docker compose up --no-build
```

The API listens on `http://localhost:7019`, with Swagger at `/swagger`. The administrator from
`.env` is created on the first start.

## Run with the .NET SDK

You need .NET 8 and a PostgreSQL server. Create
`src/E-Commerce.Presentation/appsettings.Secrets.json` (ignored by git):

```json
{
  "ConnectionStrings": { "DefaultConnection": "Host=localhost;Database=ecommerce;Username=postgres;Password=..." },
  "Security": { "EncryptionKey": "<32 random bytes, Base64>" },
  "Jwt": { "SecretKey": "<at least 32 characters>" },
  "SeedAdmin": { "Email": "...", "Password": "<at least 12 characters>" }
}
```

```bash
dotnet run --project src/E-Commerce.Presentation
```

Email and PayOS settings are optional; see `appsettings.json` for their names. For live payment
updates, register `https://<your-host>/api/payments/payos/webhook` in the PayOS dashboard.

## Tests

```bash
dotnet test
```

The tests run the API against a real PostgreSQL container, so Docker must be running. They cover
access control, concurrent checkout and cancellation, payment expiry, webhook signatures, and the
token rules.
