using MiddlewarePractical;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 解決繁體中文變成亂碼
app.Use(async (context, next) =>
{
    context.Response.Headers["Content-Type"] = "text/html; charset=utf-8";
    await next();
});
//app.MapGet("/", () => "Hello World!");

// Custom Middleware
//app.Run(async (context) =>
//{
//    await context.Response.WriteAsync("整個應用程式都會經過中間層");
//});

// Multi-Middlewares
//.Run()僅一參數, 故不執行下個中間層
//.Use()使用第2個參數, 執行下個中間層
app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("中間層1<br>");
    await next(context);
    // Server回傳Response時執行下方邏輯
    await context.Response.WriteAsync("中間層1後續邏輯<br>");
});

app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("中間層2<br>");
    await next(context);
});

// Use Custom Middleware
app.UseMiddleware<CustomMiddleware>();

app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("中間層4<br>");
    await next(context);
});

app.Run();
