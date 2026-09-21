using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Hubs;
using SecurityMasterclass.WebUI.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SecurityMasterclass.WebUI.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// SignalR
builder.Services.AddSignalR();

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddDbContext<Context>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    options.SignIn.RequireConfirmedEmail = true;
    options.User.RequireUniqueEmail = true;

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<Context>()
.AddDefaultTokenProviders();

builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromMinutes(1);
});


builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login/Index";
    options.AccessDeniedPath = "/Login/AccessDenied";
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ITDepartment", policy =>
    {
        policy.RequireClaim("Department", "IT");
    });

    options.AddPolicy("CompanyManager", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.AddRequirements(
            new CompanyManagerRequirement()
        );
    });
});

builder.Services.AddScoped<
    IAuthorizationHandler,
    CompanyManagerHandler>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager =
     scope.ServiceProvider
         .GetRequiredService<RoleManager<AppRole>>();

    var userManager =
        scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

    string[] roles = { "Admin", "User" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new AppRole
            {
                Name = role,
                IsSystemRole = true
            });
        }
    }

    var adminUser =
        await userManager.FindByNameAsync("testuser6");

    if (adminUser != null &&
        !await userManager.IsInRoleAsync(
            adminUser,
            "Admin"))
    {
        await userManager.AddToRoleAsync(
            adminUser,
            "Admin");
    }

    if (adminUser != null)
    {
        var claims =
            await userManager.GetClaimsAsync(adminUser);

        if (!claims.Any(x =>
            x.Type == "Department" &&
            x.Value == "IT"))
        {
            await userManager.AddClaimAsync(
                adminUser,
                new Claim("Department", "IT")
            );
        }
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

//app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

// SignalR Hub adresi
app.MapHub<MessageHub>("/messageHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();