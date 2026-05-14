using PlantillaArquitectura.FrontEnd.UI.Intranet;
using PlantillaArquitectura.FrontEnd.CompositionRoot;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddLocalization();
builder.Services.AddRadzenComponents();

builder.Services
    .ConfigurarServicios()
    .ConfigurarHttpClients(builder.Configuration);

var app = builder.Build();

app.UseForwardedHeaders();

string[] supportedCultures = ["es-ES", "eu-ES"];
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapGet("/Culture/Set", (string culture, string redirectUri, HttpContext context) =>
{
    if (culture != null)
    {
        var cookieValue = CookieRequestCultureProvider.MakeCookieValue(
            new RequestCulture(culture, culture));

        context.Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            cookieValue);
    }

    return Results.LocalRedirect(redirectUri);
});

app.Run();
