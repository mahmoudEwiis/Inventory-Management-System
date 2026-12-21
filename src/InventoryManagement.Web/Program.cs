using InventoryManagement.Infrastructure;
using InventoryManagement.Web;
using InventoryManagement.Web.Localization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

// Add services to the container.
builder.Services.AddInfrastructure(connectionString);

// English and Arabic. Translations live in Resources/SharedResource.ar.resx.
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddSingleton<IConfigureOptions<MvcOptions>, LocalizedModelBindingMessages>();

builder.Services.AddRazorPages()
    // Validation messages and [Display] names are looked up in the same SharedResource.
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(SharedResource)));
builder.Services.AddControllers(); // for the JSON API in Controllers/

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    // Texts: English or Arabic. Numbers and prices: always en-US (see AppLanguages).
    options.SetDefaultCulture(AppLanguages.FormatCulture);
    options.SupportedCultures = [new(AppLanguages.FormatCulture)];
    options.SupportedUICultures = AppLanguages.All.Select(l => new System.Globalization.CultureInfo(l)).ToList();
    options.DefaultRequestCulture = new RequestCulture(AppLanguages.FormatCulture, AppLanguages.English);

    // The language button's cookie wins; without it, the browser's language decides.
    options.RequestCultureProviders =
    [
        new CookieRequestCultureProvider(),
        new AcceptLanguageHeaderRequestCultureProvider()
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

app.UseHttpsRedirection();

// Before routing, so pages, validation and the API all see the chosen language.
app.UseRequestLocalization();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
app.MapControllers();

app.Run();
