using Microsoft.EntityFrameworkCore;
using RegisterationApplication.Data;

var builder = WebApplication.CreateBuilder(args);

// DbContext (uses "DefaultConnection" from appsettings.json)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// MVC + Views
builder.Services.AddControllersWithViews();

// Session for simple auth
builder.Services.AddSession(o =>
{
    o.Cookie.Name = ".RegApp.Session";
    o.IdleTimeout = TimeSpan.FromMinutes(30);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();      // << required for login
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
