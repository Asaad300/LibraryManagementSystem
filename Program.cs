using LibraryManagementSystem.Data;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Repositories.Implementations;
using LibraryManagementSystem.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ─── Database ────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ─── Session ─────────────────────────────────────────────────────────────────
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(
        builder.Configuration.GetValue<int>("Session:IdleTimeoutMinutes"));
    options.Cookie.HttpOnly   = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});
builder.Services.AddHttpContextAccessor();

// ─── Repositories ────────────────────────────────────────────────────────────
builder.Services.AddScoped<IBookRepository,        BookRepository>();
builder.Services.AddScoped<IMemberRepository,      MemberRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IDashboardRepository,   DashboardRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();

// ─── Services ────────────────────────────────────────────────────────────────
builder.Services.AddScoped<ISortService, SortService>();

// ─── MVC ─────────────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ─── Middleware Pipeline ──────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// ─── Global authentication gate ──────────────────────────────────────────────
// All requests except /Account/* and static files must have a valid session.
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? string.Empty;

    bool isPublic = path.StartsWith("/Account",  StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/css",       StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/js",        StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/images",    StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/lib",        StringComparison.OrdinalIgnoreCase);

    if (!isPublic && context.Session.GetInt32("MemberId") is null)
    {
        context.Response.Redirect("/Account/Login");
        return;
    }

    await next();
});

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ─── Ensure DB exists (EnsureCreated applies HasData seeds) ──────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();
