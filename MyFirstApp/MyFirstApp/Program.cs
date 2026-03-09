using MyFirstApp.CustomMiddleware;

var builder = WebApplication.CreateBuilder(args);
//builder.Services.AddTransient<MyCustomeMiddleware>();
var app = builder.Build();


//app.UseMiddleware<MyCustomeMiddleware>();
//app.UseMyCustomMiddleware();
app.UseHelloCustomMiddleware();


app.Run(async (HttpContext context) =>
{
    await context.Response.WriteAsync("Hello\n");
});

app.Run();
