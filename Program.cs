using GameStore.API.DataMigrations;
using GameStore.API.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.AddGameStoreDb();


var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

app.MapGamesEndpoints();
app.MapGenreEndpoints();
app.MigratDb();
app.Run();

public partial class Program { }
