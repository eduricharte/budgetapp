# BudgetApp — Fase 1 (Backend base)

## Qué incluye
- Solución .NET con Clean Architecture: Domain, Application, Infrastructure, Api
- Entidades, enums, motor de cálculo por prioridades (con pruebas unitarias)
- EF Core + PostgreSQL configurado
- Autenticación JWT + login con contraseña (BCrypt)
- Controllers: Auth, Debts (CRUD completo), Allocations, Payments

## Cómo correrlo

1. **Requisitos**: .NET 10 SDK, Docker Desktop, extensión C# Dev Kit en VS Code.

2. **Levanta PostgreSQL con Docker** (no hace falta instalarlo aparte):
   ```bash
   docker run --name budgetapp-db -e POSTGRES_PASSWORD=3du126354.$! -e POSTGRES_DB=budgetapp -p 5432:5432 -d postgres:16
   ```
   Luego actualiza la cadena de conexión en `src/BudgetApp.Api/appsettings.json` con esa contraseña.

3. **Genera el hash de tu contraseña** (para login). Crea un archivo `.cs` temporal o usa la consola de .NET:
   ```csharp
   Console.WriteLine(BCrypt.Net.BCrypt.HashPassword("tu-contraseña"));
   ```
   Copia el resultado a la variable de entorno `APP_PASSWORD_HASH`.

4. **Variables de entorno** (copia `.env.example` como referencia):
   ```
   JWT_SECRET=una-clave-larga-aleatoria
   APP_PASSWORD_HASH=el-hash-generado-en-el-paso-anterior
   ```

5. **Restaurar paquetes y crear la migración inicial**:
   ```bash
   cd BudgetApp
   dotnet restore
   dotnet tool install --global dotnet-ef   # si no lo tienes
   dotnet ef migrations add InitialCreate --project src/BudgetApp.Infrastructure --startup-project src/BudgetApp.Api
   dotnet ef database update --project src/BudgetApp.Infrastructure --startup-project src/BudgetApp.Api
   ```

6. **Correr la API**:
   ```bash
   dotnet run --project src/BudgetApp.Api
   ```
   Swagger disponible en `https://localhost:xxxx/swagger`

7. **Correr las pruebas**:
   ```bash
   dotnet test
   ```

## Siguiente paso
Fase 2 del plan: ya con esto corriendo, probar los endpoints en Swagger/Postman antes de empezar el frontend Angular.
