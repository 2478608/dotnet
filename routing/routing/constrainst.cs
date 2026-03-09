var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 1. Data Types: bool, datetime, decimal, double, float, guid, int
app.MapGet("/types/{isPremium:bool}", (bool isPremium) => $"Is Premium: {isPremium}");
app.MapGet("/event/{start:datetime}", (DateTime start) => $"Event starts at: {start}");
app.MapGet("/price/{amt:decimal}", (decimal amt) => $"Price: ${amt}");
app.MapGet("/coords/{lat:double}/{long:float}", (double lat, float lon) => $"Location: {lat}, {lon}");
app.MapGet("/user/{id:guid}", (Guid id) => $"Loading User GUID: {id}");
app.MapGet("/post/{id:int}", (int id) => $"Post ID: {id}");

// 2. Numerical Ranges: min, max, range
app.MapGet("/age/{value:min(18)}", (int value) => $"Adult access granted: {value}");
app.MapGet("/quantity/{value:max(100)}", (int value) => $"In stock: {value}");
app.MapGet("/rating/{value:range(1,5)}", (int value) => $"You rated this: {value} stars");

// 3. String Lengths: minlength, maxlength
app.MapGet("/username/{name:minlength(3)}", (string name) => $"Username: {name}");
app.MapGet("/code/{val:maxlength(5)}", (string val) => $"Short Code: {val}");

// 4. Regex Examples (3-4 variations)
// - Matches exactly 3 digits (like an area code)
app.MapGet("/area/{code:regex(^\\d{{3}}$)}", (string code) => $"Area Code: {code}");

// - Matches a specific format (e.g., product SKU like 'PROD-123')
app.MapGet("/sku/{id:regex(^PROD-\\d{{3}}$)}", (string id) => $"Product SKU: {id}");

// - Matches only lowercase letters
app.MapGet("/tag/{name:regex(^[a-z]+$)}", (string name) => $"Lowercase tag: {name}");

// - Matches a specific year format (2020-2029)
app.MapGet("/archive/{year:regex(^202[0-9]$)}", (string year) => $"Archived Year: {year}");

app.Run();