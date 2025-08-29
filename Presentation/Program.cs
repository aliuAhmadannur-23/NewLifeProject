using Data.Context; // your DbContext namespace
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// ---------------------
// Add DbContext with MySQL
// ---------------------
builder.Services.AddDbContext<NewLifeDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
);

// ---------------------
// Add Authentication + Authorization
// ---------------------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";           // redirect if not logged in
        options.AccessDeniedPath = "/Account/AccessDenied"; // redirect if forbidden
    });

builder.Services.AddAuthorization();

// ---------------------
// Add MVC
// ---------------------
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ---------------------
// Middleware Pipeline
// ---------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // ✅ Needed for CSS/JS/images

app.UseRouting();

app.UseAuthentication();  // ✅ Must come before UseAuthorization
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
