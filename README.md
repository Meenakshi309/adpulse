# AdPulse
Multi-tenant ad campaign budget tracker: C# (.NET 10 minimal API), Vue 3, MS SQL Server (Dapper), xUnit, GitHub Actions CI.

## Run
Needs .NET 10 SDK and SQL Server Express.

    cd Api
    dotnet run --urls http://localhost:5000

## Limitations
The tenant comes from a request header for demo purposes; a real system would take it from an authenticated token.
