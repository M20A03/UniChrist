using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using MySqlConnector;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using UniChristBackend.Data;
using UniChristBackend.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Port for Railway / Cloud Deployment
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

// Persist cookie and bearer-token encryption keys across cloud deployments when configured.
var keyPath = builder.Configuration["DataProtection:KeyPath"];
if (!string.IsNullOrWhiteSpace(keyPath))
{
    Directory.CreateDirectory(keyPath);
    builder.Services.AddDataProtection().SetApplicationName("UniChrist").PersistKeysToFileSystem(new DirectoryInfo(keyPath));
}

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// Register Application & DBMS Services
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<CurrentAccountValidator>();
builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, CurrentAccountAuthorizationHandler>();
builder.Services.AddScoped<LeaveRequestService>();
builder.Services.AddScoped<CampusWorkflowService>();
builder.Services.AddScoped<AcademicRecordsService>();
builder.Services.AddScoped<ProjectAccountsService>();
builder.Services.AddScoped<ProjectDocumentService>();
builder.Services.AddScoped<LiveWorkspaceService>();
builder.Services.AddScoped<Phase3Maintenance>();
if (builder.Configuration.GetValue<bool>("Database:ApplyPhase2Additions") && builder.Configuration.GetValue("LiveUpdates:MaintenanceEnabled", true))
    builder.Services.AddHostedService<Phase3MaintenanceWorker>();
builder.Services.AddScoped<IFacultyLocationService, FacultyLocationService>();
builder.Services.AddScoped<ICafeteriaService, CafeteriaService>();
builder.Services.AddScoped<IGrievanceService, GrievanceService>();
builder.Services.AddScoped<IParkingService, ParkingService>();
builder.Services.AddScoped<ParkingReservationService>();

// Configure Cookie-Based Authentication & Role-Based Authorization
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "UniChrist.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            else
                context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
            else
                context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
        options.Events.OnValidatePrincipal = async context =>
        {
            var validator = context.HttpContext.RequestServices.GetRequiredService<CurrentAccountValidator>();
            if (context.Principal == null || !await validator.IsCurrentAsync(context.Principal, context.HttpContext.RequestAborted))
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    })
    .AddBearerToken(BearerTokenDefaults.AuthenticationScheme, options => options.BearerTokenExpiration = TimeSpan.FromHours(1));

builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0, AutoReplenishment = true }));
});

// Configure Database Connection (Supports Railway MySQL Service & appsettings)
var connectionString = BuildConnectionString(builder.Configuration);

builder.Services.AddDbContext<UniChristDbContext>(options =>
{
    // A fixed provider version avoids database network I/O while resolving the context.
    // Services using explicit transactions must not run under an implicit retry strategy.
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36)));
});

// Configure Restricted CORS
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "https://unichrist.vercel.app" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("UniChristCors", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Configure Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "UniChrist Smart Campus ERP API",
        Version = "v1",
        Description = "ASP.NET Core REST API & MySQL Backend for CHRIST (Deemed to be University) - DBMS Project (BCA381-4)",
        Contact = new OpenApiContact
        {
            Name = "Mayank Raj Gupta (Lead) & Team UniChrist",
            Email = "mayank.raj@christuniversity.in"
        }
    });
});

var app = builder.Build();

// Explicit staging bootstrap only. EnsureCreated never drops existing data and does not migrate existing tables.
if (app.Configuration.GetValue<bool>("Database:InitializeEmpty"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
    await db.Database.EnsureCreatedAsync();
    app.Logger.LogInformation("Schema initialization checked; existing schemas are not migrated automatically.");
}

// Explicit additive schema rollout: creates only new phase2_ and phase3_ tables, never drops or modifies old tables.
if (app.Configuration.GetValue<bool>("Database:ApplyPhase2Additions"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<UniChristDbContext>();
    await Phase2Schema.ApplyAsync(db);
    await Phase2Schema.CheckAsync(db);
}
// Explicit one-time project administrator bootstrap, with no default password.
if (app.Configuration.GetValue<bool>("Bootstrap:EnableProjectAdmin"))
{
    using var scope = app.Services.CreateScope();
    var accounts = scope.ServiceProvider.GetRequiredService<ProjectAccountsService>();
    var created = await accounts.BootstrapAsync(app.Configuration["Bootstrap:AdminIdentifier"], app.Configuration["Bootstrap:AdminPassword"], CancellationToken.None);
    app.Logger.LogInformation("Project administrator bootstrap: {Created}", created ? "created" : "already exists");
}
// Health checks deliberately avoid public exposure of database configuration and error details.
app.MapGet("/health/live", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/health/ready", async (UniChristDbContext db, ILogger<Program> logger, CancellationToken ct) =>
{
    try
    {
        await db.Users.AsNoTracking().AnyAsync(ct);
        await db.LeaveRequests.AsNoTracking().AnyAsync(ct);
        // Readiness is independent of permission to create tables. A pre-provisioned
        // deployment must still be able to serve the authenticated workspaces.
        await Phase2Schema.CheckAsync(db, ct);
        return Results.Ok(new { status = "ready" });
    }
    catch (Exception ex) when (!ct.IsCancellationRequested)
    {
        logger.LogWarning("Readiness probe failed: {ErrorType}", ex.GetType().Name);
        return Results.Json(new { status = "not_ready" }, statusCode: 503);
    }
});

// Seed Database automatically on startup (Development only)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<UniChristDbContext>();
        var passwordService = services.GetRequiredService<IPasswordService>();
        DbInitializer.Initialize(context, passwordService);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogWarning(ex, "Could not seed MySQL database on startup. Verify MySQL server connectivity and ConnectionStrings:DefaultConnection.");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "UniChrist ERP API v1");
        c.RoutePrefix = "swagger";
    });
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Railway terminates TLS at its public edge. Do not redirect internal health probes.
if (!app.Configuration.GetValue<bool>("Hosting:EdgeTerminatesTls"))
    app.UseWhen(context => !context.Request.Path.StartsWithSegments("/health"), branch => branch.UseHttpsRedirection());
app.UseStaticFiles();
// Preserve API authentication/authorization and health status codes. Only render HTML error pages for browser routes.
app.UseWhen(context => HttpMethods.IsGet(context.Request.Method) && !context.Request.Path.StartsWithSegments("/api") && !context.Request.Path.StartsWithSegments("/health"), branch => branch.UseStatusCodePagesWithReExecute("/Home/NotFoundPage", "?statusCode={0}"));

app.UseRouting();
app.UseCors("UniChristCors");
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();

Console.WriteLine("=================================================================");
Console.WriteLine("  UniChrist Campus ERP Backend Server (ASP.NET Core + C# + MySQL)");
Console.WriteLine("=================================================================");

app.Run();

// Helper method to automatically construct MySQL connection string from Railway environment variables or local appsettings
static string BuildConnectionString(IConfiguration config)
{
    // 1. Check for Railway MySQL discrete variables
    var mysqlHost = Environment.GetEnvironmentVariable("MYSQLHOST");
    var mysqlPort = Environment.GetEnvironmentVariable("MYSQLPORT") ?? "3306";
    var mysqlUser = Environment.GetEnvironmentVariable("MYSQLUSER");
    var mysqlPass = Environment.GetEnvironmentVariable("MYSQLPASSWORD");
    var mysqlDb   = Environment.GetEnvironmentVariable("MYSQLDATABASE") ?? "railway";

    if (!string.IsNullOrEmpty(mysqlHost) && !string.IsNullOrEmpty(mysqlUser))
    {
        Console.WriteLine($"[Config] Detected Railway MySQL Service: {mysqlHost}:{mysqlPort} (DB: {mysqlDb})");
        return new MySqlConnectionStringBuilder { Server = mysqlHost, Port = uint.Parse(mysqlPort), Database = mysqlDb, UserID = mysqlUser, Password = mysqlPass ?? "", CharacterSet = "utf8mb4", SslMode = MySqlSslMode.Required }.ConnectionString;
    }

    // 2. Check for MYSQL_URL or DATABASE_URL (URI format: mysql://user:pass@host:port/db)
    var mysqlUrl = Environment.GetEnvironmentVariable("MYSQL_URL") ?? Environment.GetEnvironmentVariable("DATABASE_URL");
    if (!string.IsNullOrEmpty(mysqlUrl) && mysqlUrl.StartsWith("mysql://", StringComparison.OrdinalIgnoreCase))
    {
        try
        {
            var uri = new Uri(mysqlUrl);
            var userInfo = uri.UserInfo.Split(':', 2);
            var user = Uri.UnescapeDataString(userInfo[0]);
            var pass = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "";
            var db = uri.AbsolutePath.TrimStart('/');
            var p = uri.Port > 0 ? uri.Port : 3306;
            Console.WriteLine($"[Config] Detected Railway MYSQL_URL: {uri.Host}:{p}");
            return new MySqlConnectionStringBuilder { Server = uri.Host, Port = (uint)p, Database = Uri.UnescapeDataString(db), UserID = user, Password = pass, CharacterSet = "utf8mb4", SslMode = MySqlSslMode.Required }.ConnectionString;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Invalid MYSQL_URL configuration.", ex);
        }
    }

    // 3. Fallback to appsettings.json / User Secrets / UNICHRIST_CONNECTION_STRING
    return Environment.GetEnvironmentVariable("UNICHRIST_CONNECTION_STRING")
        ?? config.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("MySQL connection string is not configured. Set UNICHRIST_CONNECTION_STRING or ConnectionStrings:DefaultConnection.");
}



// Enables ASP.NET Core integration tests against the actual application pipeline.
public partial class Program { }
