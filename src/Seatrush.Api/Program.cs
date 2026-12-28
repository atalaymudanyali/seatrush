using Seatrush.Api.Endpoints;
using Seatrush.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
app.MapHealthEndpoints();
app.Run();
