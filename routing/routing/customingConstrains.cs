/*using routing.CustomConstraints;

var builder = WebApplication.CreateBuilder(args);

// 1. Register services BEFORE builder.Build()
builder.Services.AddRouting(options =>
{
    options.ConstraintMap.Add("months", typeof(MonthsCustomConstrain));
});

var app = builder.Build();

// 2. Corrected Route Mapping
app.MapGet("/sales/{year:int:min(1900)}/{month:months}", async (context) =>
{
    // Extracting values from the route
    var year = context.Request.RouteValues["year"];
    var month = context.Request.RouteValues["month"];

    await context.Response.WriteAsync($"Sales report for: {month} {year}");
});

app.Run();*/