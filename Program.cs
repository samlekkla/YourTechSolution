using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Konfigurera MongoDB-anslutningen
var mongoConnection = builder.Configuration.GetConnectionString("MongoConnection");
if (!string.IsNullOrEmpty(mongoConnection))
{
    builder.Services.AddSingleton<IMongoClient>(new MongoClient(mongoConnection));
    builder.Services.AddSingleton<IMongoDatabase>(provider =>
    {
        var client = provider.GetRequiredService<IMongoClient>();
        return client.GetDatabase("YourTechSolutionDB");
    });
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
