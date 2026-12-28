using Seatrush.Api.Docs;
using Seatrush.Api.Endpoints;
using Seatrush.Api.Errors;
using Seatrush.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddErrorFormat();
builder.Services.AddApiDocs();

var app = builder.Build();

// "migrate" updates the tables and stops. It runs once, before any copy of the API starts.
if (args is ["migrate"])
{
    await app.Services.MigrateDatabaseAsync();
    return;
}

app.UseErrorFormat();
app.MapHealthEndpoints();
app.MapApiDocs();
app.Run();
