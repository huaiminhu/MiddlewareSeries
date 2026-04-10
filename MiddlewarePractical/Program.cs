var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//app.MapGet("/", () => "Hello World!");
app.Run(async (context) =>
{
    await context.Response.WriteAsync("整個應用程式都會經過中間層");
});

app.Run();
