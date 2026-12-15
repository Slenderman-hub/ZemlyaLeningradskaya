using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Zemlya.Data;
using Zemlya.Data.Models;
using Zemlya.Web.Components;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5001", "https://localhost:5002");

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=zemlya.db"));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/login";
});

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorization();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (args.Length > 0 && args[0] == "--seed")
{
    using var seedScope = app.Services.CreateScope();
    await Seeder.SeedFullAsync(seedScope.ServiceProvider);
    return;
}

using (var scope = app.Services.CreateScope())
{
    await Seeder.SeedMinimalAsync(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapPost("/api/account/login", async (
    LoginRequest request,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) =>
{
    var user = await userManager.FindByEmailAsync(request.Email)
               ?? await userManager.FindByNameAsync(request.Email);

    if (user is null)
        return Results.BadRequest("Неверный email или пароль");

    var result = await signInManager.PasswordSignInAsync(
        user,
        request.Password,
        isPersistent: false,
        lockoutOnFailure: false);

    return result.Succeeded
        ? Results.Ok()
        : Results.BadRequest("Неверный email или пароль");
}).AllowAnonymous();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}