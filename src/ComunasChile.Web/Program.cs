using ComunasChile.Web.Middleware;
using ComunasChile.Web.Models;
using ComunasChile.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext());

builder.Services.AddOptions<ApiSettings>()
    .Bind(builder.Configuration.GetSection(ApiSettings.SectionName))
    .Validate(o => !string.IsNullOrWhiteSpace(o.BaseUrl), "ApiSettings:BaseUrl es obligatorio.")
    .ValidateOnStart();

var apiSettings = builder.Configuration.GetSection(ApiSettings.SectionName).Get<ApiSettings>()!;

builder.Services.AddHttpContextAccessor();

// Typed HttpClient con IHttpClientFactory
builder.Services.AddHttpClient<IComunasApiClient, ComunasApiClient>(client =>
{
    client.BaseAddress = new Uri(apiSettings.BaseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(apiSettings.TimeoutSeconds);
    client.DefaultRequestHeaders.Accept.Clear();
    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
});

// Session (para persistir el JWT del usuario autenticado)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromMinutes(60);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// Cookie authentication para el front
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opt =>
    {
        opt.LoginPath = "/Account/Login";
        opt.LogoutPath = "/Account/Logout";
        opt.AccessDeniedPath = "/Account/AccesoDenegado";
        opt.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        opt.SlidingExpiration = true;
        opt.Cookie.HttpOnly = true;
        opt.Cookie.SameSite = SameSiteMode.Lax;
    });

builder.Services.AddAuthorization();

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

try
{
    Log.Information("Iniciando Comunas de Chile - Web");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "La aplicacion Web no pudo iniciarse.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
