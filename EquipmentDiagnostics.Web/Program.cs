using EquipmentDiagnostics.Core;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Register Core Services
// We create the simulator and ingestion service as Singletons so they persist across reloads
var simulator = new TelemetrySimulator();
var ingestionService = new TelemetryIngestionService(simulator);
ingestionService.Start(); // Start on app startup

builder.Services.AddSingleton<ITelemetrySimulator>(simulator);
builder.Services.AddSingleton<ITelemetryIngestionService>(ingestionService);
builder.Services.AddSingleton<SnapshotManager>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
