# EV Charging Planner — Backend

ASP.NET Core Web API for comparing the electricity generation mix, finding a cleaner charging window, and managing charger reservations. The React frontend is here: https://github.com/bulvin/EvChargingPlannerFE

## Run locally

Requirements: .NET 11 SDK and/or Docker, PostgreSQL. Run commands from the backend repository root (`EvChargingPlanner`)

### API on the host, PostgreSQL in Docker

```sh
docker compose up -d postgres
```

Configure the API through .NET User Secrets:

```sh
dotnet user-secrets set "ConnectionStrings:Planner" "Host=localhost;Port=5432;Database=Planner;Username=postgres;Password=postgres"
dotnet user-secrets set "Jwt:Issuer" "EvChargingPlanner"
dotnet user-secrets set "Jwt:Audience" "EvChargingPlanner.Api"
dotnet user-secrets set "Jwt:ExpiresInMinutes" "60"
```

Generate a random Base64 signing key with either OpenSSL or Node.js:

```sh
openssl rand -base64 32
# Alternative:
node -e "console.log(require('node:crypto').randomBytes(32).toString('base64'))"
```

Save the generated value, replacing the placeholder:

```sh
dotnet user-secrets set "Jwt:SigningKey" "<GENERATED_BASE64_KEY>"
dotnet run 
```

The API is available at `http://localhost:5227`; interactive documentation is at `http://localhost:5227/scalar/v1`. Development startup applies EF migrations and inserts sample data automatically.

| Development account | Password |
| --- | --- |
| `john@example.com` | `Dev!Password123` |
| `sam@example.com` | `Dev!Password123` |

### API and PostgreSQL in Docker

The existing `compose.override.yaml` is configured for Windows: it mounts User Secrets and HTTPS certificates from `%APPDATA%`. It expects `ev-charging-planner.pem` and `ev-charging-planner.key` in `%APPDATA%/ASP.NET/Https`.

If needed, create that directory and export the development certificate:

```sh
dotnet dev-certs https --trust
dotnet dev-certs https --export-path "%APPDATA%/ASP.NET/Https/ev-charging-planner.pem" --format PEM --no-password
```

The `%APPDATA%` syntax above is for Windows Command Prompt; use the corresponding expanded path in another shell. On macOS/Linux, adjust the two host mount paths in the override.

For this mode, change the User Secrets connection string to use `Host=postgres` instead of `Host=localhost`, then run:

```sh
docker compose up --build
```

HTTP remains on port 5227; HTTPS is on port 7029. 

## Design decisions

- **Vertical slices:** each feature owns its endpoint, handler, request/response types, and validation where needed. Shared infrastructure lives in `Common`, `Data`, and `Services`.
- **PostgreSQL and EF Core:** migrations define the schema; data access uses `PlannerDbContext` directly rather than adding a generic repository layer.
- **Validation:** FluentValidation handles request validation; unexpected exceptions go through the global handler.
- **Identity and JWT:** ASP.NET Core Identity hashes passwords. The API issues bearer tokens and restricts reservation management to the signed-in owner.
- **Incomplete forecasts:** in observed responses, the upstream API usually provides complete data for today and tomorrow, while the day after tomorrow often has missing intervals. Daily averages are therefore calculated from the available 30-minute intervals; missing intervals are not counted as zero clean energy.
- **Charging-window search:** a duration of 1–6 hours is evaluated over tomorrow and the following day. Only consecutive intervals are combined; 
- **Reservations:** active time overlaps are checked before creation; adjacent reservations are allowed. Cancellation retains history, releases the slot, and is allowed only before the reservation starts.

## Tests

```sh
dotnet test
```
xUnit, TestContainers,

Integration Tests cover account registration and login, reservation ownership, overlapping and adjacent reservations, invalid requests, and cancellation rules. These flows are essential to the application: failures could prevent users from reserving a charger, accept conflicting reservations, or let someone view or cancel another user’s reservation.

## Deployment


1. [001-schema.sql](scripts/database/001-schema.sql) — idempotent schema generated from EF migrations.
2. [002-demo-data.sql](scripts/database/002-demo-data.sql) — inserts the three sample chargers without duplicating them.

After adding migrations, regenerate the schema script and apply it

```sh
dotnet tool restore
dotnet ef migrations script --idempotent --project src/EvChargingPlanner.Api --output scripts/database/001-schema.sql
```

## Additional features

-  Profile, JWT authentication, Regier/login
-  paginated reservation lists.

