namespace MyFirstApp.CustomMiddleware
{
    public class MyCustomeMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await context.Response.WriteAsync("my custom middleeware starts\n");
            await next(context);
            await context.Response.WriteAsync("My Custom middleware ends\n");
        }
    }

    public static class CustomMiddlewareExtention
    {
        public static IApplicationBuilder UseMyCustomMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<MyCustomeMiddleware>();
        }
    }
}
