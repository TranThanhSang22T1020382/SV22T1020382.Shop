using SV22T1020382.BusinessLayers;
using SV22T1020382.Shop;

var builder = WebApplication.CreateBuilder(args);
// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
// ✅ BẮT BUỘC phải có cái này
builder.Services.AddDistributedMemoryCache();

// ✅ Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 🔥 CONNECTION STRING
string connectionString = builder.Configuration.GetConnectionString("SV22T1020382")
    ?? throw new Exception("ConnectionString not found");

Configuration.Initialize(connectionString);

builder.Services.AddControllersWithViews();

var app = builder.Build();
ApplicationContext.Configure(
    app.Services.GetRequiredService<IHttpContextAccessor>(),
    app.Services.GetRequiredService<IWebHostEnvironment>(),
    builder.Configuration
);

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();