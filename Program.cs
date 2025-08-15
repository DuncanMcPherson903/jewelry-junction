using JewelryJunction.Services;
using JewelryJunction.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<DatabaseService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbService = scope.ServiceProvider.GetRequiredService<DatabaseService>();
    await dbService.InitializeDatabaseAsync();
    await dbService.SeedDatabaseAsync();
}

app.MapGet("/", () => "Welcome to Jewelry Junction API!");

app.MapJewelryEndpoints();
app.MapGemstoneEndpoints();
app.MapMetalEndpoints();
app.MapStyleEndpoints();
app.MapOrderEndpoints();


app.Run();
