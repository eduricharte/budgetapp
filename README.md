# BudgetApp

App personal de presupuesto: reparte tus ingresos entre deudas y categorías según prioridad.

## Qué incluye
- **Backend**: .NET con Clean Architecture (Domain, Application, Infrastructure, Api), EF Core + PostgreSQL, JWT + login con contraseña (BCrypt), motor de cálculo por prioridades con pruebas unitarias.
  Controllers: Auth, Categories, Debts, Income, Allocations, Payments.
- **Frontend**: Angular (standalone components) — login, dashboard, ingreso, deudas, categorías.
- **Deploy**: backend con Docker en Render, frontend en Cloudflare Pages.

## Correr el backend localmente

1. **Requisitos**: .NET 10 SDK, Docker Desktop.

2. **Levanta PostgreSQL con Docker**:
   ```bash
   docker run --name budgetapp-db -e POSTGRES_PASSWORD=tu-password -e POSTGRES_DB=budgetapp -p 5432:5432 -d postgres:16
   ```

3. **Variables de entorno** — copia [`src/BudgetApp.Api/.env.example`](src/BudgetApp.Api/.env.example) como referencia y configúralas como variables de entorno reales (o en `appsettings.Development.json`, que no se trackea):
   - `ConnectionStrings__DefaultConnection` — con el password que usaste en el paso 2
   - `JWT_SECRET` — clave larga y aleatoria
   - `APP_PASSWORD_HASH` — genera el hash de tu contraseña:
     ```csharp
     Console.WriteLine(BCrypt.Net.BCrypt.HashPassword("tu-contraseña"));
     ```
   - `ALLOWED_ORIGINS` — opcional, orígenes extra permitidos por CORS (localhost:4200 ya está permitido siempre)

4. **Restaurar paquetes y crear la base de datos**:
   ```bash
   dotnet restore
   dotnet tool install --global dotnet-ef   # si no lo tienes
   dotnet ef database update --project src/BudgetApp.Infrastructure --startup-project src/BudgetApp.Api
   ```

5. **Correr la API**:
   ```bash
   dotnet run --project src/BudgetApp.Api
   ```
   Swagger disponible en `https://localhost:xxxx/swagger`.

6. **Correr las pruebas**:
   ```bash
   dotnet test
   ```

## Correr el frontend localmente

```bash
cd frontend
npm install
npm start
```
Sirve en `http://localhost:4200`. Apunta a `http://localhost:5000/api` en desarrollo ([environment.development.ts](frontend/src/environments/environment.development.ts)).

## Deploy
- **Backend**: `src/BudgetApp.Api/Dockerfile` (multi-stage, build + runtime). Desplegado en Render, leyendo variables de entorno para conexión, JWT y CORS.
- **Frontend**: Cloudflare Pages, build automático desde `main` (`frontend/.nvmrc` fija la versión de Node).
