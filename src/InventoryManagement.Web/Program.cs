using System.Data.Common;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Infrastructure;
using InventoryManagement.Infrastructure.Identity;
using InventoryManagement.Web;
using InventoryManagement.Web.Errors;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

// Add services to the container.
builder.Services.AddInfrastructure(connectionString);

// Who is signed in, for the stock history.
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

// Shows the stored UTC times in the warehouse's time zone.
builder.Services.AddSingleton<AppTimeZone>();

// English and Arabic. Translations live in Resources/SharedResource.ar.resx.
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddSingleton<IConfigureOptions<MvcOptions>, LocalizedModelBindingMessages>();

builder.Services.AddRazorPages()
    // Validation messages and [Display] names are looked up in the same SharedResource.
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(SharedResource)));
builder.Services.AddControllers(); // for the JSON API in Controllers/
builder.Services.AddExceptionHandler<ApiExceptionHandler>(); // its errors are JSON too

// Every page and the API need a signed-in user, unless marked [AllowAnonymous]
// (the login, language and error pages, and the static files).
builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "InventoryMS.Auth";
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";

    // The API answers 401 instead of sending its caller to the login page.
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.IsApiCall())
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }

        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };

    // Identity now and then checks the cookie against the database. If the database
    // can't be used, keep the (signed, unexpired) cookie and check on the next request:
    // failing here would also break the error page.
    options.Events.OnValidatePrincipal = async context =>
    {
        try
        {
            await SecurityStampValidator.ValidatePrincipalAsync(context);
        }
        catch (Exception ex) when (ex is DbException || ex.InnerException is DbException)
        {
            context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>()
                .LogWarning(ex, "Could not check the sign-in cookie; the database can't be used.");
        }
    };
});

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    // Texts: English or Arabic. Numbers and prices: always en-US (see AppLanguages).
    options.SetDefaultCulture(AppLanguages.FormatCulture);
    options.SupportedCultures = [new(AppLanguages.FormatCulture)];
    options.SupportedUICultures = AppLanguages.All.Select(l => new System.Globalization.CultureInfo(l)).ToList();
    options.DefaultRequestCulture = new RequestCulture(AppLanguages.FormatCulture, AppLanguages.English);

    // The language button's cookie wins; without it, the default from the Settings page.
    options.RequestCultureProviders =
    [
        new CookieRequestCultureProvider(),
        new DefaultLanguageRequestCultureProvider()
    ];
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// An empty 404 or 400 answer gets the friendly page too; the API keeps its own answers.
app.UseWhen(context => !context.Request.IsApiCall(),
    branch => branch.UseStatusCodePagesWithReExecute("/Error", "?code={0}"));

app.UseHttpsRedirection();

// Before routing, so pages, validation and the API all see the chosen language.
app.UseRequestLocalization();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// CSS, scripts and images load without signing in (the login page needs them).
app.MapStaticAssets().AllowAnonymous();
app.MapRazorPages()
   .WithStaticAssets();
app.MapControllers();

// The first account, from the SeedAdmin settings, when the database has none.
await AdminSeeder.SeedAdminAsync(app.Services);

// A mistyped TimeZone setting stops the app here, not on the first page that shows a date.
app.Services.GetRequiredService<AppTimeZone>();

app.Run();
