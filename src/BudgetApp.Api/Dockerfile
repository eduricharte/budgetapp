FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/BudgetApp.Domain/BudgetApp.Domain.csproj", "src/BudgetApp.Domain/"]
COPY ["src/BudgetApp.Application/BudgetApp.Application.csproj", "src/BudgetApp.Application/"]
COPY ["src/BudgetApp.Infrastructure/BudgetApp.Infrastructure.csproj", "src/BudgetApp.Infrastructure/"]
COPY ["src/BudgetApp.Api/BudgetApp.Api.csproj", "src/BudgetApp.Api/"]
RUN dotnet restore "src/BudgetApp.Api/BudgetApp.Api.csproj"

COPY . .
WORKDIR "/src/src/BudgetApp.Api"
RUN dotnet publish "BudgetApp.Api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "BudgetApp.Api.dll"]
