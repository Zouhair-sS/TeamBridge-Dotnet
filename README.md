<div align="center">

  <img src="assets/teambridge-logo.png" alt="TeamBridge Logo" width="110" />

  <h1>TeamBridge</h1>

  <p>
    A collaborative workspace for managing teams, tracking projects and tasks,<br />
    mapping member skills, and keeping everyone aligned on events and notifications.
  </p>

  <p>
    <img src="https://img.shields.io/badge/.NET-10-0D1C42?style=flat-square&logo=dotnet&logoColor=FCF1D0" alt=".NET 10" />
    <img src="https://img.shields.io/badge/ASP.NET%20Core-Web%20API-22396F?style=flat-square&logo=dotnet&logoColor=white" alt="ASP.NET Core" />
    <img src="https://img.shields.io/badge/EF%20Core-Pomelo%209.0-0D1C42?style=flat-square&logo=nuget&logoColor=white" alt="EF Core Pomelo" />
    <img src="https://img.shields.io/badge/Angular-21-DD0031?style=flat-square&logo=angular&logoColor=white" alt="Angular 21" />
    <img src="https://img.shields.io/badge/Database-TiDB%20Cloud%20%7C%20MySQL%208-22396F?style=flat-square&logo=mysql&logoColor=white" alt="TiDB Cloud / MySQL 8" />
    <img src="https://img.shields.io/badge/Auth-JWT%20%2B%20BCrypt-010736?style=flat-square&logo=jsonwebtokens&logoColor=FCF1D0" alt="JWT Auth" />
  </p>

</div>

---

## Overview

**TeamBridge** brings everyday team, project, and association management into one minimal, modern web platform. It pairs an **ASP.NET Core (.NET 10)** REST API backed by **Entity Framework Core** and **MySQL 8 / TiDB Cloud** with an **Angular 21** single-page application using role-based access control.

## Key Features

| Module | What it does |
| :--- | :--- |
| **Dashboard & Analytics** | Role-aware KPI overview, task stage breakdown, project progress pillars, upcoming events, and quick actions. |
| **Projects** | Create, edit, and track projects with timelines, statuses (`IDEE`, `EN_COURS`, `SUSPENDU`, `TERMINE`), teams, and planned vs. consumed budgets. |
| **Tasks & Kanban Board** | Switch between a 4-column Kanban board and list view with priorities, deadlines, late-task alerts, and guarded status transitions. |
| **Teams** | Organize members by department with designated team leads, live member stats, and hover detail popovers. |
| **Skills & Competencies** | Manage a categorized skills catalog and let members track their own proficiency levels (`DEBUTANT`–`EXPERT`) and years of experience. |
| **Events** | Schedule meetings, trainings, outings, and public events with capacity limits and one-click registration/unregistration. |
| **Comments** | Discuss tasks with threaded replies and role-aware deletion rights (author or `ADMIN`). |
| **Notifications & Reminders** | In-app notifications with read/mark-all-read support, plus a daily **09:00** background job reminding assignees of tasks due within 3 days. |
| **Auth & Security** | Stateless JWT access (24 h) and refresh (7 d) tokens, per-request active-account check, BCrypt password hashing, and transactional writes. |
| **API-Ready Modules** | File attachments (`<= 10 MB`), action audit history (`ADMIN`), and task assignee suggestions are implemented in the REST API and ready for UI wiring. |

## Roles & Access

- **`ADMIN`** — Full access across users, skills catalog, action history API, teams, projects, tasks, events, and comment moderation.
- **`RESPONSABLE`** — Manage projects, tasks, and day-to-day coordination (API also authorizes team creation/editing and full event management).
- **`MEMBRE`** — View dashboard, projects, and teams; update status on assigned tasks; comment; register for events; manage profile, skills, and notifications.

## Project Structure

```text
TeamBridge-Dotnet/
├── assets/
│   └── teambridge-logo.png
├── teambridge-backend-csharp/
│   ├── TeamBridge.sln
│   └── TeamBridge.Api/          # ASP.NET Core (.NET 10) REST API
│       ├── Controllers/         # 12 REST controllers + [Authorize] rules
│       ├── Services/            # Business rules, seeding, 09:00 reminder job
│       ├── Repositories/        # EF Core data-access layer
│       ├── Entities/            # 12 domain entities & 8 enums
│       ├── DTOs/                # Auth, Requests, Responses & DtoMapper
│       ├── Data/                # AppDbContext & DataSeeder
│       ├── Migrations/          # EF Core database migrations
│       ├── Security/            # JWT issuance, validation, CurrentUser & roles
│       ├── Middleware/          # ExceptionMiddleware, TransactionFilter, validation
│       ├── Serialization/       # JSON converters & Swagger/OpenAPI config
│       └── Exceptions/          # Domain exception types
└── teambridge-frontend/         # Angular 21 SPA (standalone, lazy-loaded, SCSS)
    ├── public/images/avatars/   # Optimized portrait assets for auth hero
    └── src/app/
        ├── core/                # Guards, JWT interceptor, models, services, constants
        ├── features/            # Auth, dashboard, projects, tasks, teams, events, skills, notifications, users, profile
        └── shared/              # Layout (sidebar/navbar), UI components, directives, pipes
```

## Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Frontend** | Angular 21, TypeScript, SCSS, RxJS, locally bundled `Plus Jakarta Sans` & `Material Icons` |
| **Backend** | ASP.NET Core (.NET 10), C#, `BCrypt.Net-Next 4.0.3`, `JwtBearer 10.0.0`, `Swashbuckle 9.0.6` |
| **ORM & Database** | Entity Framework Core via `Pomelo.EntityFrameworkCore.MySql 9.0.0`, `MySqlConnector 2.6.1`, MySQL 8 / TiDB Cloud |

---

## Getting Started

### Prerequisites

- **SDK .NET 10** — verify with `dotnet --list-sdks`
- **Node.js** & **npm 11+**
- **TiDB Cloud Serverless** account *(recommended)* **or** **MySQL 8** running locally
- **MySQL Workbench** *(optional, for inspecting the database)*

> **Security notice:** Never commit database passwords, JWT signing keys, or admin seed passwords to Git. This project stores local secrets with **`dotnet user-secrets`** (outside the repository).

---

### 1. Database Setup

#### Option A — TiDB Cloud *(Recommended)*

1. Create a **TiDB Cloud Serverless** cluster and note its connection values from the **Connect** modal:
   - **Host:** `gateway01.<region>.prod.aws.tidbcloud.com`
   - **Port:** `4000`
   - **User:** `<YOUR_TIDB_USER>` *(usually `<cluster-prefix>.root`)*
   - **Password:** `<YOUR_TIDB_PASSWORD>` *(never commit this value)*
2. Create the database in TiDB Cloud (or in MySQL Workbench after Step 2 below):

```sql
CREATE DATABASE IF NOT EXISTS teambridge_cs CHARACTER SET utf8mb4;
```

#### Option B — Local MySQL 8

```sql
CREATE DATABASE teambridge_cs CHARACTER SET utf8mb4;
```

---

### 2. Configure MySQL Workbench *(for TiDB Cloud)*

1. Open **MySQL Workbench** and click **+** to add a new connection.
2. Fill in the connection fields:
   - **Caption:** `TeamBridge` *(or any name you like)*
   - **Connection Method:** `mysql`
   - **Host Name or IP Address:** paste your TiDB host **with no leading or trailing spaces** (e.g., `gateway01.eu-central-1.prod.aws.tidbcloud.com`)
   - **Port:** `4000`
   - **User Name:** `<YOUR_TIDB_USER>` *(no extra spaces)*
3. Under **Authentication**, click **Store Password** and paste `<YOUR_TIDB_PASSWORD>`.
4. Open the **TLS** tab and set the TLS mode to **`REQUIRED`** *(or `VERIFY_IDENTITY` / `VERIFY_CA` with the TiDB Cloud CA certificate)*.
5. Click **Test Connection**, then **OK**.
6. Double-click the connection and verify the schema and seeded tables after running the API once:

```sql
USE teambridge_cs;
SHOW TABLES;
SELECT id, email, nom, prenom, role, is_active FROM users;
```

---

### 3. Configure Backend Secrets (`dotnet user-secrets`)

Run these commands inside **`teambridge-backend-csharp/TeamBridge.Api`** *(because that folder contains `TeamBridge.Api.csproj`, which already defines `<UserSecretsId>`)*. If you run them from `teambridge-backend-csharp/`, append `--project TeamBridge.Api`.

```powershell
cd teambridge-backend-csharp/TeamBridge.Api

# Option A — TiDB Cloud connection string (use VerifyFull if TLS verification is required)
dotnet user-secrets set "ConnectionStrings:Default" "server=<YOUR_TIDB_HOST>;port=4000;database=teambridge_cs;user=<YOUR_TIDB_USER>;password=<YOUR_TIDB_PASSWORD>;SslMode=Required"

# Option B — Local MySQL 8 connection string (instead of Option A)
# dotnet user-secrets set "ConnectionStrings:Default" "server=localhost;port=3306;database=teambridge_cs;user=<YOUR_MYSQL_USER>;password=<YOUR_MYSQL_PASSWORD>"

# Generate a random 64-character JWT signing key (must be >= 32 bytes)
$bytes = New-Object byte[] 48
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
dotnet user-secrets set "Jwt:Secret" ([Convert]::ToBase64String($bytes))

# Initial seed credentials (used only when the users table is empty)
dotnet user-secrets set "Seed:AdminEmail" "<YOUR_ADMIN_EMAIL>"
dotnet user-secrets set "Seed:AdminPassword" "<YOUR_STRONG_ADMIN_PASSWORD>"
dotnet user-secrets set "Seed:DemoPassword" "<YOUR_DEMO_PASSWORD>"
```

On **macOS / Linux**, generate `Jwt:Secret` with:

```bash
dotnet user-secrets set "Jwt:Secret" "$(openssl rand -base64 48)"
```

Confirm all 5 keys are stored:

```powershell
dotnet user-secrets list
```

> **Re-seeding tip:** `DataSeeder` only runs when `"Seed": { "Enabled": true }` (set in `appsettings.Development.json`) **and** the `users` table is empty. To apply new seed credentials to an existing dev database, drop and recreate `teambridge_cs` first, then restart the API:
>
> ```sql
> DROP DATABASE teambridge_cs;
> CREATE DATABASE teambridge_cs CHARACTER SET utf8mb4;
> ```

---

### 4. Run the Backend

```powershell
cd teambridge-backend-csharp/TeamBridge.Api
dotnet run
```

On startup, Entity Framework Core applies pending migrations and seeds initial demo users, teams, projects, tasks, skills, events, and notifications (when `users` is empty).

- **API base URL:** `http://localhost:8081`
- **Swagger UI:** `http://localhost:8081/swagger`

---

### 5. Run the Frontend

Open a second terminal:

```bash
cd teambridge-frontend
npm install
npm start
```

Open **`http://localhost:4200`** in your browser.

---

## Production Environment Variables

`dotnet user-secrets` is for local development only. In production, supply the same keys as environment variables using double underscores (`__`):

| Variable | Description |
| :--- | :--- |
| `ConnectionStrings__Default` | Full MySQL / TiDB Cloud connection string |
| `Jwt__Secret` | Random secret key (at least 32 bytes) |
| `Seed__Enabled` | Set to `false` in production after initial bootstrap |
| `Seed__AdminEmail` | Admin email for first-run seeding (if enabled) |
| `Seed__AdminPassword` | Admin password for first-run seeding (if enabled) |
| `Seed__DemoPassword` | Demo account password for first-run seeding (if enabled) |

---

## API Endpoints

All endpoints require a `Bearer` JWT token by default except `POST /api/auth/login`, `POST /api/auth/refresh`, `POST /api/auth/logout`, and public registration (`POST /api/users`).

| Prefix | Purpose | Access Notes |
| :--- | :--- | :--- |
| `/api/auth` | Login, refresh token, logout, current user (`/me`) | `login`, `refresh`, `logout` public |
| `/api/dashboard` | Role-scoped summary stats (`/stats`) | Authenticated (`nbUtilisateurs` only for `ADMIN`) |
| `/api/projets` | Project CRUD, participants, members, budget tracking | Write/filter/budget: `ADMIN`, `RESPONSABLE` |
| `/api/taches` | Task CRUD, status updates (`PATCH /{id}/statut?nouveauStatut=...`), suggestions | Create/delete/late: `ADMIN`, `RESPONSABLE`; `MEMBRE` can change status on own tasks |
| `/api/equipes` | Team CRUD, membership, team lead, team stats | Create/edit/members: `ADMIN`, `RESPONSABLE`; delete: `ADMIN` |
| `/api/competences` | Skills catalog, category stats, user search, recommendations | Create/update/delete: `ADMIN` |
| `/api/evenements` | Event CRUD, period filter, stats, registration/unregistration | Create/update/delete: `ADMIN`, `RESPONSABLE` |
| `/api/commentaires` | Threaded comments and replies on tasks | Delete: author or `ADMIN` |
| `/api/fichiers` | File upload (`<= 10 MB`), download, delete | Scoped to project/task access |
| `/api/notifications` | Unread/all notifications, mark read / mark all read | Self or `ADMIN` |
| `/api/historique` | Audit trail by entity, user, action, period, stats | `ADMIN` only |
| `/api/users` | Registration, profile, user CRUD, user skills/projects/teams | `POST` public (`MEMBRE` role unless `ADMIN`); delete: `ADMIN` |

---

## Useful Commands

**Backend (`teambridge-backend-csharp/TeamBridge.Api`):**

```bash
dotnet build                                  # Compile the API
dotnet run                                    # Run migrations, seed, and start on :8081
dotnet ef migrations add <MigrationName>      # Create a new EF Core migration
dotnet user-secrets list                      # Inspect configured dev secrets
```

**Frontend (`teambridge-frontend`):**

```bash
npm start                                     # Start Angular dev server on :4200
npm run build                                 # Build production bundle
npm test                                      # Run unit tests (Vitest)
```

---

## Troubleshooting

| Issue | Fix |
| :--- | :--- |
| `Could not find a MSBuild project file` when running `dotnet user-secrets` | `cd` into `teambridge-backend-csharp/TeamBridge.Api` first, or add `--project TeamBridge.Api`. |
| `NETSDK1045: The current .NET SDK does not support targeting .NET 10.0` | Your `PATH` points to an older SDK (e.g., .NET 9). Install .NET 10 system-wide or invoke your .NET 10 binary directly (`& "$env:USERPROFILE\.dotnet\dotnet.exe" run`). |
| `Unknown MySQL server host ' gateway01...' (11001)` in MySQL Workbench | Remove the leading or trailing space from **Host Name or IP Address**, and verify **TLS** is set to `REQUIRED`. |
| `InvalidOperationException: Jwt:Secret doit contenir au moins 32 caractères` | Set a 32+ byte `Jwt:Secret` in `dotnet user-secrets` (see Step 3 above). |
| `Configuration manquante : Seed:AdminEmail` (or `AdminPassword` / `DemoPassword`) | Set all three `Seed:*` keys in `dotnet user-secrets`, or set `"Seed": { "Enabled": false }` if the DB is already populated. |

---

<div align="center">
  <sub>Built with ASP.NET Core (.NET 10) &amp; Angular 21 — EMSI Casablanca (2026 / 2027)</sub>
</div>
