using Experiment04_SessionCookiesFilters.Filters;

var builder = WebApplication.CreateBuilder(args);

// MVC services
builder.Services.AddScoped<ExecutionTimeFilter>();
builder.Services.AddScoped<CustomExceptionFilter>();

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.AddService<ExecutionTimeFilter>();
    options.Filters.AddService<CustomExceptionFilter>();
});

// In-memory cache for session
builder.Services.AddDistributedMemoryCache();

// Session configuration
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.Name = ".WiproLab.Session";
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

// Enable session middleware
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();