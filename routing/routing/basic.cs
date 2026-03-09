/*
    
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Map("map1", async (context) =>
{
    await context.Response.WriteAsync("this is map 1");
});

app.Map("files/{filename}.{extentions}", static async (context) =>
{
    string fileans = Convert.ToString(context.Request.RouteValues["filename"]);
    await context.Response.WriteAsync($"this is in file {fileans}");

});


//defailt params
app.Map("files/{filename}.{extension=txt}", static async (context) =>
{
    // Accessing route values from the dictionary
    string? file = context.Request.RouteValues["filename"]?.ToString();
    string? ext = context.Request.RouteValues["extension"]?.ToString();

    await context.Response.WriteAsync($"File: {file}, Extension: {ext}");
});

//options params
app.Map("files/{filename}.{extension?}", static async (context) =>
{
    string? file = context.Request.RouteValues["filename"]?.ToString();

    // Check if the optional value exists in the dictionary
    if (context.Request.RouteValues.TryGetValue("extension", out var ext))
    {
        await context.Response.WriteAsync($"File {file} has extension {ext}");
    }
    else
    {
        await context.Response.WriteAsync($"File {file} has no extension provided");
    }
});

app.MapFallback(async (context) =>
{
    await context.Response.WriteAsync($"recived at {context.Request.Path}");
});

app.Run();


*/