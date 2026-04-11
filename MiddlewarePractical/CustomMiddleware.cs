namespace MiddlewarePractical
{
    public class CustomMiddleware
    {
        private readonly RequestDelegate _next;
        public CustomMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext context) 
        {
            context.Response.WriteAsync("中間層3<br>");
            return _next(context);   
        }

    }
}
