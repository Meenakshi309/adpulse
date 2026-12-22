using Dapper;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);
var cs = builder.Configuration["Db"] ??
    @"Server=.\SQLEXPRESS;Database=AdPulse;Trusted_Connection=True;TrustServerCertificate=True";
var app = builder.Build();

// Create the database and table on first run
var master = new SqlConnectionStringBuilder(cs) { InitialCatalog = "master" };
using (var db = new SqlConnection(master.ConnectionString))
    db.Execute("IF DB_ID('AdPulse') IS NULL CREATE DATABASE AdPulse");
using (var db = new SqlConnection(cs))
    db.Execute(File.ReadAllText(Path.Combine(app.Environment.ContentRootPath, "schema.sql")));

app.UseDefaultFiles();
app.UseStaticFiles();

// Every query filters by TenantId so one client never sees another's data
app.MapGet("/api/campaigns", async ([Microsoft.AspNetCore.Mvc.FromHeader(Name = "X-Tenant-Id")] int tenant) =>
{
    using var db = new SqlConnection(cs);
    return await db.QueryAsync("SELECT Id, Name, Budget, Spent FROM Campaigns WHERE TenantId = @tenant ORDER BY Id DESC", new { tenant });
});

app.MapPost("/api/campaigns", async (NewCampaign c, [Microsoft.AspNetCore.Mvc.FromHeader(Name = "X-Tenant-Id")] int tenant) =>
{
    if (CampaignRules.Validate(c) is { } error) return Results.BadRequest(new { error });
    using var db = new SqlConnection(cs);
    var id = await db.ExecuteScalarAsync<int>(
        "INSERT INTO Campaigns (TenantId, Name, Budget) OUTPUT INSERTED.Id VALUES (@tenant, @Name, @Budget)",
        new { tenant, c.Name, c.Budget });
    app.Logger.LogInformation("Campaign {Id} created for tenant {Tenant}", id, tenant);
    return Results.Created($"/api/campaigns/{id}", new { id });
});

app.MapPost("/api/campaigns/{id:int}/spend", async (int id, Spend s, [Microsoft.AspNetCore.Mvc.FromHeader(Name = "X-Tenant-Id")] int tenant) =>
{
    if (s.Amount <= 0) return Results.BadRequest(new { error = "Amount must be greater than zero" });
    using var db = new SqlConnection(cs);
    // One atomic UPDATE, so parallel requests cannot overspend
    var rows = await db.ExecuteAsync(
        "UPDATE Campaigns SET Spent = Spent + @Amount WHERE Id = @id AND TenantId = @tenant AND Spent + @Amount <= Budget",
        new { id, tenant, s.Amount });
    return rows == 1 ? Results.NoContent() : Results.Conflict(new { error = "Over budget or campaign not found" });
});

app.MapDelete("/api/campaigns/{id:int}", async (int id, [Microsoft.AspNetCore.Mvc.FromHeader(Name = "X-Tenant-Id")] int tenant) =>
{
    using var db = new SqlConnection(cs);
    var rows = await db.ExecuteAsync("DELETE FROM Campaigns WHERE Id = @id AND TenantId = @tenant", new { id, tenant });
    return rows == 1 ? Results.NoContent() : Results.NotFound();
});

app.Run();
