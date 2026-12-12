# Team Task Board

A full-stack Kanban task management application built with **React + TypeScript (Vite)**, **ASP.NET Core Web API (.NET 10 / C#)**, **MySQL 8**, and **Firebase (Authentication + Firestore)**.

Signed-in users can create projects, manage tasks across **To Do**, **In Progress**, and **Done** columns, filter by priority and search by title, discuss tasks with **live Firestore comments**, and view an **overdue tasks report** grouped by assignee.

---

## Project Structure

```text
TeamTaskBoard/
├── backend/
│   ├── .env.example
│   ├── TeamTaskBoard.Api/
│   │   ├── Controllers/     # HTTP endpoints only (no DB code)
│   │   ├── Services/        # Business logic, ownership checks & queries
│   │   ├── Interfaces/      # Service contracts for DI
│   │   ├── DTOs/            # Request/response shapes & validation
│   │   ├── Models/          # EF Core entities (User, Project, TaskItem)
│   │   ├── Data/            # AppDbContext (MySQL Fluent API mapping)
│   │   ├── Extensions/      # ClaimsPrincipal Firebase UID/email helpers
│   │   ├── Program.cs       # DI, JWT Bearer auth, CORS, error handling
│   │   └── TeamTaskBoard.Api.http
│   └── TeamTaskBoard.Api.Tests/ # xUnit unit tests for TaskService
├── frontend/
│   ├── .env.example
│   └── src/
│       ├── components/      # Navbar, ProtectedRoute, TaskFormModal, TaskDetailsPanel
│       ├── context/         # AuthContext (Firebase Auth state)
│       ├── lib/             # Firebase SDK initialization
│       ├── pages/           # AuthPage, ProjectsPage, ProjectBoardPage, OverdueReportPage
│       ├── services/        # api.ts (centralized fetch + Bearer token)
│       └── types/           # TypeScript interfaces matching backend DTOs
├── schema.sql               # MySQL tables, foreign keys, and indexes
└── seed.sql                 # Sample users, projects, and tasks
```

---

## Quick Start (Under 10 Minutes)

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Node.js 20+](https://nodejs.org/) and [pnpm](https://pnpm.io/)
- [Docker](https://www.docker.com/) (or a local MySQL 8 server)
- A free [Firebase](https://console.firebase.google.com/) project with **Email/Password Authentication** and **Cloud Firestore** enabled

### 1. Start MySQL & Load Schema / Seed Data

```powershell
docker run --name taskboard-mysql `
  -e MYSQL_ROOT_PASSWORD=yourpassword `
  -e MYSQL_DATABASE=team_task_board `
  -p 3306:3306 -d mysql:8.4
```

Load `schema.sql` (and optionally `seed.sql` for sample data):

```powershell
Get-Content schema.sql | docker exec -i taskboard-mysql mysql -u root -pyourpassword
Get-Content seed.sql   | docker exec -i taskboard-mysql mysql -u root -pyourpassword
```

### 2. Configure & Run the Backend

Set the MySQL connection string and Firebase Project ID using environment variables (see `backend/.env.example`) or `dotnet user-secrets`:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Port=3306;Database=team_task_board;User=root;Password=yourpassword;"
$env:Firebase__ProjectId = "your-firebase-project-id"

dotnet run --project backend/TeamTaskBoard.Api
```

The API runs on `http://localhost:5265`. In Development mode, you can verify database connectivity at `GET http://localhost:5265/api/health/database`.

### 3. Configure & Run the Frontend

Copy `frontend/.env.example` to `frontend/.env` and fill in your Firebase Web App config:

```powershell
Copy-Item frontend/.env.example frontend/.env
```

Install dependencies and start Vite:

```powershell
pnpm --dir frontend install
pnpm --dir frontend dev
```

Open `http://localhost:5173`, sign up with an email and password, create a project, and start managing tasks.

### 4. Run Backend Unit Tests (xUnit)

```powershell
dotnet test backend/TeamTaskBoard.Api.Tests
```

---

## Environment Variables

### Frontend (`frontend/.env` — see `frontend/.env.example`)
| Variable | Purpose |
|---|---|
| `VITE_API_BASE_URL` | Backend base URL (default: `http://localhost:5265`) |
| `VITE_FIREBASE_API_KEY` | Firebase Web API key |
| `VITE_FIREBASE_AUTH_DOMAIN` | Firebase Auth domain |
| `VITE_FIREBASE_PROJECT_ID` | Firebase Project ID |
| `VITE_FIREBASE_STORAGE_BUCKET` | Firebase Storage bucket |
| `VITE_FIREBASE_MESSAGING_SENDER_ID` | Firebase Messaging sender ID |
| `VITE_FIREBASE_APP_ID` | Firebase Web App ID |

### Backend (see `backend/.env.example`)
| Variable | Purpose |
|---|---|
| `ConnectionStrings__DefaultConnection` | MySQL connection string for `team_task_board` |
| `Firebase__ProjectId` | Firebase Project ID used to validate JWT `iss` and `aud` |

---

## API Endpoints

All `/api/projects`, `/api/tasks`, and `/api/reports` endpoints require `Authorization: Bearer <Firebase ID Token>`. See [TeamTaskBoard.Api.http](backend/TeamTaskBoard.Api/TeamTaskBoard.Api.http) for runnable request examples.

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/projects` | List signed-in user's projects |
| `POST` | `/api/projects` | Create a project (auto-registers verified Firebase user in `users` on first call) |
| `GET` | `/api/projects/{id}/tasks` | List tasks for an owned project (`status`, `priority`, `search`, `page`, `pageSize`) |
| `POST` | `/api/projects/{id}/tasks` | Create a task inside an owned project |
| `PUT` | `/api/tasks/{id}` | Update a task (including status changes) |
| `DELETE` | `/api/tasks/{id}` | Delete a task |
| `GET` | `/api/reports/overdue-by-user` | Count overdue, not-done tasks grouped by assignee (single SQL `JOIN` + `GROUP BY`) |

Errors across the API use one consistent JSON format: `{ "error": "...", "details": { ... } }`.

---

## Key Design Decisions

1. **Why Entity Framework Core (over Dapper)?**  
   EF Core gives strong compile-time type safety, clean LINQ query composition for dynamic optional filters (`status`, `priority`, `search`, pagination), and automatic SQL parameterization — while still allowing raw SQL via `Database.SqlQuery<T>` where a specific hand-written query is needed (such as the `JOIN` + `GROUP BY` overdue report).

2. **Database Indexes & How They Support Task Filtering**  
   In `schema.sql`, `tasks` includes:
   - **`idx_tasks_project_status (project_id, status)`**: A composite index whose leftmost column (`project_id`) directly speeds up `GET /api/projects/{id}/tasks` and also accelerates combined `WHERE project_id = ? AND status = ?` queries without a full table scan.
   - **`idx_tasks_priority (priority)`**: Supports priority filtering.
   - **`idx_tasks_due_date (due_date)`**: Helps MySQL filter `due_date < UTC_DATE()` for the overdue report.

3. **Firebase JWT Verification & User Isolation**  
   The backend validates Firebase ID tokens using `Microsoft.AspNetCore.Authentication.JwtBearer` against Google's public OpenID configuration (`https://securetoken.google.com/{projectId}`). This validates signature, issuer, audience, and expiration without needing a private service-account JSON key on the server. Every service query filters by the verified `firebaseUid` (returning `404` for unauthorized or missing IDs so User A can never view, modify, or probe User B's projects or tasks).

4. **MySQL for Tasks vs. Firestore for Comments**  
   Projects and tasks benefit from relational integrity (foreign keys, `ON DELETE CASCADE`, structured `JOIN` + `GROUP BY` reporting) in MySQL. Task comments (`tasks/{taskId}/comments`) benefit from Firestore's built-in real-time `onSnapshot` push updates without building WebSockets.

5. **Frontend Request Safety**  
   `ProjectBoardPage` uses `useEffect` with an `AbortController` so rapid typing in the search box cancels stale in-flight HTTP requests before they can overwrite newer results.

---

## Known Gaps & What I Would Do Next

- **Frontend tests:** Add React Testing Library component tests for `TaskFormModal` and `ProjectBoardPage` (backend xUnit service tests are already included).
- **Pagination metadata:** Return `{ items, totalCount, page, pageSize }` from `GET /api/projects/{id}/tasks` so the UI knows the exact total page count.
- **Drag-and-drop:** Add drag-and-drop between Kanban columns in addition to the status dropdown.
- **Firestore security rules:** Tighten Firestore rules further by verifying task ownership (e.g., via custom claims or backend-signed tokens) rather than only checking `request.auth != null`.
- **Docker Compose:** Add a `docker-compose.yml` to launch MySQL and the ASP.NET Core API together.

---

## AI Tools Disclosure

AI coding assistance (Google Antigravity) was used as a mentor and pair-programming aid during development to review architecture, explain ASP.NET Core / EF Core / Firebase / React concepts, and help implement and debug components.
