using System.Text.Json.Serialization;
using RailOps.Endpoints;
using RailOps.Services;

var builder = WebApplication.CreateBuilder(args);

// Send enums as text (OnTime, Delayed...) instead of numbers in the JSON
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// One shared copy of each service for the whole app
builder.Services.AddSingleton<NotificationService>();
builder.Services.AddSingleton<UndoService>();
builder.Services.AddSingleton<TrainService>();
builder.Services.AddSingleton<IncidentService>();
builder.Services.AddSingleton<PlatformService>();
builder.Services.AddSingleton<RoutingService>();

var app = builder.Build();

app.UseDefaultFiles();   // opens index.html by default
app.UseStaticFiles();    // serves the website files in wwwroot

app.MapTrainEndpoints();
app.MapIncidentEndpoints();
app.MapPlatformEndpoints();
app.MapRoutingEndpoints();

app.Run();