var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// "Is the process alive?" It doesn't look at the database: that's a separate question.
app.MapGet("/healthz", () => Results.Ok(new { status = "alive" }));

app.Run();
