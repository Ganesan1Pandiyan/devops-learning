using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var connStr = builder.Configuration.GetConnectionString("Default");

app.MapGet("/", () => "Ganesan's Learning API is running!");
app.MapGet("/health", async () =>
{
    try
    {
        await using var conn = new NpgsqlConnection(connStr);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT 1", conn);
        await cmd.ExecuteScalarAsync();
        return Results.Ok("Healthy");
    }
    catch
    {
        return Results.StatusCode(503);
    }
});
app.MapGet("/learning", async () =>
{
    await using var conn = new NpgsqlConnection(connStr);
    await conn.OpenAsync();
    await using var cmd = new NpgsqlCommand(
        "SELECT week, topic FROM learning ORDER BY week", conn);
    await using var reader = await cmd.ExecuteReaderAsync();

    var list = new List<object>();
    while (await reader.ReadAsync())
        list.Add(new { week = reader.GetInt32(0), topic = reader.GetString(1) });
    return list;
});

app.Run();
