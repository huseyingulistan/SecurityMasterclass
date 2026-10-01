using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Authorization;
using SecurityMasterclass.WebUI.Hubs;
using SecurityMasterclass.WebUI.Middleware;
using SecurityMasterclass.WebUI.Services;
using System.Security.Claims;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
});


// =========================================================
// MVC
// =========================================================

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(
        new AutoValidateAntiforgeryTokenAttribute()
    );
});

// =========================================================
// SIGNALR
// =========================================================

builder.Services.AddSignalR();


// =========================================================
// EMAIL
// =========================================================

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings")
);

builder.Services.AddScoped<IEmailService, EmailService>();

// =========================================================
// SECURITY SETTINGS SERVICE
// =========================================================

builder.Services.AddScoped<
    ISecuritySettingsService,
    SecuritySettingsService
>();

builder.Services.AddScoped<
    INotificationService,
    NotificationService
>();

builder.Services.AddScoped<
    INotificationSettingsService,
    NotificationSettingsService
>();


// =========================================================
// DATABASE
// =========================================================

builder.Services.AddDbContext<Context>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"
        )
    )
);


// =========================================================
// IDENTITY
// =========================================================

builder.Services
    .AddIdentity<AppUser, AppRole>(options =>
    {
        // E-posta doðrulanmadan giriþ yapýlamaz.
        options.SignIn.RequireConfirmedEmail = false;
        // Ayný e-posta ile birden fazla kullanýcý oluþturulamaz.
        options.User.RequireUniqueEmail = false;


        // =====================================================
        // PASSWORD POLICY
        // =====================================================

        options.Password.RequiredLength = 8;

        options.Password.RequireDigit = true;

        options.Password.RequireLowercase = true;

        options.Password.RequireUppercase = true;

        options.Password.RequireNonAlphanumeric = true;

        options.Password.RequiredUniqueChars = 1;


        // =====================================================
        // ACCOUNT LOCKOUT
        // =====================================================

        options.Lockout.MaxFailedAccessAttempts = 5;

        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);

        options.Lockout.AllowedForNewUsers = true;
    })
    .AddEntityFrameworkStores<Context>()
.AddSignInManager<DynamicSignInManager>()
.AddDefaultTokenProviders();

// =========================================================
// DYNAMIC PASSWORD VALIDATOR
// =========================================================

builder.Services.RemoveAll<IPasswordValidator<AppUser>>();

builder.Services.AddScoped<
    IPasswordValidator<AppUser>,
    DynamicPasswordValidator
>();


// =========================================================
// DYNAMIC USER VALIDATOR
// =========================================================

builder.Services.AddScoped<
    IUserValidator<AppUser>,
    DynamicUserValidator
>();

// =========================================================
// DYNAMIC SECURITY STAMP VALIDATOR
// =========================================================

builder.Services.RemoveAll<ISecurityStampValidator>();

builder.Services.AddScoped<
    ISecurityStampValidator,
    DynamicSecurityStampValidator
>();


builder.Services.AddScoped<
    IDynamicLockoutService,
    DynamicLockoutService
>();




// =========================================================
// AUTHENTICATION COOKIE
// =========================================================

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath =
        "/Login/Index";

    options.AccessDeniedPath =
        "/Login/AccessDenied";


    options.Cookie.Name =
        "SecurityMasterclass.Auth";


    // JavaScript authentication cookie'sine eriþemez.
    options.Cookie.HttpOnly =
        true;


    options.Cookie.SameSite =
        SameSiteMode.Lax;


    // Development ortamýnda LAN üzerinden
    // HTTP testlerini bozmuyoruz.
    //
    // Production ortamýnda cookie
    // sadece HTTPS üzerinden gönderilir.
    options.Cookie.SecurePolicy =
        builder.Environment.IsDevelopment()

            ? CookieSecurePolicy.SameAsRequest

            : CookieSecurePolicy.Always;


    options.ExpireTimeSpan =
        TimeSpan.FromHours(8);


    options.SlidingExpiration =
        true;
});


// =========================================================
// ANTI-FORGERY
// =========================================================

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.HttpOnly =
        true;


    options.Cookie.SameSite =
        SameSiteMode.Lax;


    options.Cookie.SecurePolicy =
        builder.Environment.IsDevelopment()

            ? CookieSecurePolicy.SameAsRequest

            : CookieSecurePolicy.Always;
});


// =========================================================
// AUTHORIZATION
// =========================================================

builder.Services.AddAuthorization(options =>
{
    // =====================================================
    // IT DEPARTMENT POLICY
    // =====================================================

    options.AddPolicy(
        "ITDepartment",
        policy =>
        {
            policy.RequireClaim(
                "Department",
                "IT"
            );
        }
    );


    // =====================================================
    // COMPANY MANAGER POLICY
    // =====================================================

    options.AddPolicy(
        "CompanyManager",
        policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.AddRequirements(
                new CompanyManagerRequirement()
            );
        }
    );
});


builder.Services.AddScoped<
    IAuthorizationHandler,
    CompanyManagerHandler>();


// =========================================================
// RATE LIMITING
// =========================================================

builder.Services.AddRateLimiter(options =>
{
    // Limit aþýlýrsa HTTP 429 döner.
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;


    // =====================================================
    // GLOBAL RATE LIMIT
    //
    // IP baþýna:
    // 120 istek / dakika
    // =====================================================

    options.GlobalLimiter =
      PartitionedRateLimiter
          .Create<HttpContext, string>(
              httpContext =>
              {
                  var ipAddress =
                      httpContext.Connection
                          .RemoteIpAddress?
                          .ToString()
                      ?? "unknown";


                  return RateLimitPartition
                      .GetFixedWindowLimiter(
                          partitionKey:
                              ipAddress,

                          factory:
                              _ =>
                                  new FixedWindowRateLimiterOptions
                                  {
                                      PermitLimit =
                                          builder.Environment.IsDevelopment()
                                              ? 1000
                                              : 300,

                                      Window =
                                          TimeSpan.FromMinutes(1),

                                      QueueLimit =
                                          0,

                                      AutoReplenishment =
                                          true
                                  }
                      );
              }
          );


    // =====================================================
    // AUTH RATE LIMIT
    //
    // Login
    // Forgot Password
    // Reset Password
    //
    // IP baþýna:
    // 10 istek / dakika
    // =====================================================

    options.AddPolicy(
        "AuthPolicy",
        httpContext =>
        {
            var ipAddress =
                httpContext.Connection
                    .RemoteIpAddress?
                    .ToString()
                ?? "unknown";


            return RateLimitPartition
                .GetFixedWindowLimiter(
                    partitionKey:
                        ipAddress,

                    factory:
                        _ =>
                            new FixedWindowRateLimiterOptions
                            {
                                PermitLimit =
                                    10,

                                Window =
                                    TimeSpan.FromMinutes(1),

                                QueueLimit =
                                    0,

                                AutoReplenishment =
                                    true
                            }
                );
        }
    );
});


// =========================================================
// BUILD
// =========================================================

var app = builder.Build();


// =========================================================
// SYSTEM ROLE SEED
// =========================================================

using (var scope = app.Services.CreateScope())
{
    var roleManager =
        scope.ServiceProvider
            .GetRequiredService<
                RoleManager<AppRole>>();


    var userManager =
        scope.ServiceProvider
            .GetRequiredService<
                UserManager<AppUser>>();


    string[] roles =
    {
        "Admin",
        "User"
    };


    // =====================================================
    // SYSTEM ROLES
    //
    // Admin ve User sistem rolleri her ortamda bulunmalýdýr.
    // =====================================================

    foreach (var role in roles)
    {
        if (!await roleManager
                .RoleExistsAsync(role))
        {
            var roleResult =
                await roleManager.CreateAsync(
                    new AppRole
                    {
                        Name =
                            role,

                        IsSystemRole =
                            true
                    }
                );


            if (!roleResult.Succeeded)
            {
                var errors =
                    string.Join(
                        ", ",
                        roleResult.Errors.Select(
                            x => x.Description
                        )
                    );


                throw new InvalidOperationException(
                    $"'{role}' sistem rolü oluþturulamadý: {errors}"
                );
            }
        }
    }


    // =====================================================
    // DEVELOPMENT TEST ADMIN
    //
    // testuser6 sadece Development ortamýnda
    // otomatik olarak Admin + IT yetkisi alýr.
    //
    // Production ortamýnda test hesabýna otomatik
    // ayrýcalýk verilmez.
    // =====================================================

    if (app.Environment.IsDevelopment())
    {
        var adminUser =
            await userManager
                .FindByNameAsync(
                    "testuser6"
                );


        if (adminUser != null)
        {
            // =================================================
            // ADMIN ROLE
            // =================================================

            if (!await userManager
                    .IsInRoleAsync(
                        adminUser,
                        "Admin"
                    ))
            {
                var addRoleResult =
                    await userManager
                        .AddToRoleAsync(
                            adminUser,
                            "Admin"
                        );


                if (!addRoleResult.Succeeded)
                {
                    var errors =
                        string.Join(
                            ", ",
                            addRoleResult.Errors.Select(
                                x => x.Description
                            )
                        );


                    throw new InvalidOperationException(
                        $"Development admin rolü atanamadý: {errors}"
                    );
                }
            }


            // =================================================
            // IT CLAIM
            // =================================================

            var claims =
                await userManager
                    .GetClaimsAsync(
                        adminUser
                    );


            var hasITClaim =
                claims.Any(
                    x =>
                        x.Type == "Department"
                        &&
                        x.Value == "IT"
                );


            if (!hasITClaim)
            {
                var claimResult =
                    await userManager
                        .AddClaimAsync(
                            adminUser,
                            new Claim(
                                "Department",
                                "IT"
                            )
                        );


                if (!claimResult.Succeeded)
                {
                    var errors =
                        string.Join(
                            ", ",
                            claimResult.Errors.Select(
                                x => x.Description
                            )
                        );


                    throw new InvalidOperationException(
                        $"Development IT claim atanamadý: {errors}"
                    );
                }
            }
        }
    }
}


// =========================================================
// HTTP PIPELINE
// =========================================================


// =========================================================
// PRODUCTION ERROR HANDLING + HTTPS
// =========================================================

if (!app.Environment.IsDevelopment())
{
    // Kullanýcýya exception / stack trace gösterme.
    app.UseExceptionHandler(
        "/Home/Error"
    );


    // Tarayýcýya HTTPS kullanýmýný hatýrlat.
    app.UseHsts();


    // HTTP -> HTTPS
    app.UseHttpsRedirection();
}


// =========================================================
// SECURITY HEADERS
// =========================================================

app.Use(async (context, next) =>
{
    // =====================================================
    // MIME SNIFFING
    // =====================================================

    context.Response.Headers[
        "X-Content-Type-Options"
    ] = "nosniff";


    // =====================================================
    // CLICKJACKING
    // =====================================================

    context.Response.Headers[
        "X-Frame-Options"
    ] = "DENY";


    // =====================================================
    // REFERRER POLICY
    // =====================================================

    context.Response.Headers[
        "Referrer-Policy"
    ] =
        "strict-origin-when-cross-origin";


    // =====================================================
    // PERMISSIONS POLICY
    // =====================================================

    context.Response.Headers[
        "Permissions-Policy"
    ] =
        "camera=(), microphone=(), geolocation=()";


    // =====================================================
    // CONTENT SECURITY POLICY
    //
    // Inline script ve inline style kullanýmý kaldýrýldý.
    //
    // Chart.js þu anda jsDelivr üzerinden geldiði için
    // jsDelivr script kaynaðý olarak izinli.
    //
    // SignalR için ws / wss baðlantýlarýna izin veriliyor.
    // =====================================================
    var connectSources =
        app.Environment.IsDevelopment()
            ? "connect-src 'self' ws: wss: http://localhost:* https://localhost:*;"
            : "connect-src 'self' ws: wss:;";


    context.Response.Headers[
        "Content-Security-Policy"
    ] =
        "default-src 'self'; " +
        "script-src 'self' https://cdn.jsdelivr.net; " +
        "style-src 'self'; " +
        "img-src 'self' data:; " +
        "font-src 'self'; " +
        connectSources +
        "object-src 'none'; " +
        "base-uri 'self'; " +
        "frame-ancestors 'none'; " +
        "form-action 'self';";


    await next();
});


// =========================================================
// ROUTING
// =========================================================

app.UseRouting();


// =========================================================
// RATE LIMITING
// =========================================================

app.UseRateLimiter();


// =========================================================
// AUTHENTICATION
// =========================================================

app.UseAuthentication();



// =========================================================
// MAINTENANCE MODE
// =========================================================

app.UseMiddleware<MaintenanceModeMiddleware>();

// =========================================================
// AUTHORIZATION
// =========================================================

app.UseAuthorization();


// =========================================================
// STATIC ASSETS
// =========================================================

app.MapStaticAssets();


// =========================================================
// SIGNALR
// =========================================================

app.MapHub<MessageHub>(
    "/messageHub"
);


// =========================================================
// MVC ROUTE
// =========================================================

app.MapControllerRoute(
        name:
            "default",

        pattern:
            "{controller=Home}/{action=Index}/{id?}"
    )
    .WithStaticAssets();


app.Run();