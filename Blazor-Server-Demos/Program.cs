using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using BlazorDemos.Components;
using BlazorDemos.Shared;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Syncfusion.Blazor.Popups;
using Syncfusion.Blazor;
using SmartComponents.LocalEmbeddings;
using Syncfusion.Blazor.SmartComponents;
using BlazorDemos.Service;
using FileManagerAI.Services;
using Microsoft.AspNetCore.Http;
using Syncfusion.Licensing;
using System;
using System.Net.Http;
using Microsoft.AspNetCore.Components;
using Syncfusion.Blazor.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using Microsoft.Extensions.FileProviders;
using System.IO;
using AIAssistview.Service;
using Syncfusion.Telemetry;
using System.ClientModel.Primitives;
using System.ClientModel;


var licenseKey = "";
// Optional: supply the Syncfusion license key at run time (for example, from a container secret).
var licenseKeyFromEnvironment = Environment.GetEnvironmentVariable("SYNCFUSION_LICENSE_KEY");
if (!string.IsNullOrWhiteSpace(licenseKeyFromEnvironment))
{
    licenseKey = licenseKeyFromEnvironment;
}
var builder = WebApplication.CreateBuilder(args);
Telemetry.Disable();
builder.Services.AddScoped(sp =>
{
    NavigationManager UriHelper = sp.GetRequiredService<NavigationManager>();
    return new HttpClient { BaseAddress = new Uri(UriHelper.BaseUri) };
});
// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents()
    .AddHubOptions(options =>
    {
        options.ClientTimeoutInterval = TimeSpan.FromMinutes(5);
        options.HandshakeTimeout = TimeSpan.FromSeconds(30);
        options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    });
SyncfusionLicenseProvider.RegisterLicense(licenseKey);


#region Cloudflare AI Gateway + BYOK configuration
// Account / gateway ids are not secrets. The gateway token and BYOK alias should come from env vars / config.
string cfAccountId = Environment.GetEnvironmentVariable("AI_ACCOUNT_ID")
   ?? "Replace your account ID";

string cfGatewayId = Environment.GetEnvironmentVariable("AI_GATEWAY_ID")
   ?? "Replace your gateway ID";

// Value sent in the "cf-aig-authorization: Bearer ..." header (only needed if the gateway is authenticated).
string cfGatewayToken = Environment.GetEnvironmentVariable("AI_API_TOKEN")
   ?? "Replace your API token";

// Value sent in the "cf-aig-byok-alias" header (leave empty to use the gateway's default key alias).
string cfByokAlias = Environment.GetEnvironmentVariable("AI_BYOK_ALIAS")
   ?? "Replace your BYOK alias";

// Model name sent to OpenAI through the gateway, e.g. gpt-4o-mini.
string cfModel = "gpt-4.1-mini";

// NOTE: the OpenAI SDK appends "/chat/completions" itself, so the endpoint stops at "/openai".
string cfEndpoint = $"https://gateway.ai.cloudflare.com/v1/{cfAccountId}/{cfGatewayId}/openai";
#endregion

#region AI Integration
builder.Services.AddScoped<FileManagerService>();
// Local Embeddings
builder.Services.AddSingleton<LocalEmbedder>();
// Smart Components
/* Cloudflare AI Gateway + BYOK (OpenAI key is stored in Cloudflare, not in this app) */

var cfClientOptions = new OpenAIClientOptions
{
    Endpoint = new Uri(cfEndpoint)
};
// Adds cf-aig-authorization / cf-aig-byok-alias and removes the Authorization header just before the request is sent.
cfClientOptions.AddPolicy(
    new CloudflareGatewayPolicy(cfGatewayToken, cfByokAlias),
    PipelinePosition.BeforeTransport);

// The SDK requires a credential object; the value is never sent because the policy strips the Authorization header.
OpenAIClient openAIClient = new OpenAIClient(new ApiKeyCredential("byok-placeholder"), cfClientOptions);
IChatClient AIChatClient = openAIClient.GetChatClient(cfModel).AsIChatClient();
builder.Services.AddChatClient(AIChatClient);
builder.Services.AddSyncfusionSmartComponents()
    .InjectOpenAIInference();
builder.Services.AddSingleton<IChatInferenceService, SyncfusionAIService>();
builder.Services.AddScoped<UserTokenService>();
builder.Services.AddScoped<AzureAIService>(sp =>
{
    var userTokenService = sp.GetRequiredService<UserTokenService>();
    return new AzureAIService(userTokenService, AIChatClient, openAIClient); 
});
builder.Services.AddScoped<AIAssistService>(sp =>
{
    var userTokenService = sp.GetRequiredService<UserTokenService>();
    return new AIAssistService(userTokenService, AIChatClient);
});

#endregion
builder.Services.AddControllers();
builder.Services.AddServerSideBlazor();
builder.Services.AddScoped<SfDialogService>();
builder.Services.AddScoped<AIService>();
builder.Services.AddHttpClient();
builder.Services.AddScoped<SampleService>();
builder.Services.AddSingleton<DeviceMode>();
builder.Services.AddMemoryCache();
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.MinimumSameSitePolicy = SameSiteMode.Strict;
});

#region Localization
// Set the resx file folder path to access
            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
            builder.Services.AddSyncfusionBlazor();
            // Register the Syncfusion locale service to customize the  SyncfusionBlazor component locale culture
            builder.Services.AddSingleton(typeof(ISyncfusionStringLocalizer), typeof(SyncfusionLocalizer));

            var supportedCultures = new[] { "en-US", "de-DE", "fr-CH", "zh-CN","ar" };
            var localizationOptions = new RequestLocalizationOptions()
                        .SetDefaultCulture("en-US")
                        .AddSupportedCultures(supportedCultures)
                        .AddSupportedUICultures(supportedCultures);
    #endregion
        builder.Services.AddServerSideBlazor().AddCircuitOptions(option => { option.DetailedErrors = true; });
        builder.Services.AddSignalR(o => { o.MaximumReceiveMessageSize = 102400000; });

    // Set HSTS value is 1 year. see https://aka.ms/aspnetcore-hsts.
    builder.Services.AddHsts(options =>
    {
        options.IncludeSubDomains = true;
        options.MaxAge = TimeSpan.FromDays(730);
    });
	var app = builder.Build();
    // Optional path base (for example "/demos") when the app is hosted under a sub-path
    // without IIS virtual directories, such as in a Linux container. Empty by default.
    var pathBase = app.Configuration["PathBase"];
    if (!string.IsNullOrEmpty(pathBase))
    {
        app.UsePathBase(pathBase);
    }
    #region Localization
        app.UseRequestLocalization(localizationOptions);
        // Apply currency override from cookie (e.g., when neutral 'ar' selects AED)
        app.Use(async (context, next) =>
        {
            try
            {
                var currency = context.Request.Cookies["currency"];
                if (!string.IsNullOrEmpty(currency))
                {
                    var current = System.Globalization.CultureInfo.CurrentCulture;
                    var clone = new System.Globalization.CultureInfo(current.Name);
                    var nf = (System.Globalization.NumberFormatInfo)clone.NumberFormat.Clone();
                    nf.CurrencySymbol = currency;
                    clone.NumberFormat = nf;
                    System.Globalization.CultureInfo.CurrentCulture = clone;
                    System.Globalization.CultureInfo.CurrentUICulture = clone;
                }
            }
            catch
            {
                // ignore any errors and continue
            }
            await next();
        });
    #endregion

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }
    app.UseStatusCodePagesWithRedirects("~/Error");
    app.UseHttpsRedirection();
    app.UseCookiePolicy(
    new CookiePolicyOptions
    {
        Secure = CookieSecurePolicy.Always
    });
    app.UseDefaultFiles();
#if NET10_0_OR_GREATER
app.MapStaticAssets();
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(
        Path.Combine(app.Environment.ContentRootPath, "wwwroot", "DemoBaseDirectory")),
        RequestPath = "/DemoBaseDirectory"
    });
#else
app.UseStaticFiles();
#endif
    app.UseRouting();
    app.UseAntiforgery();
    app.MapRazorComponents<App>()
    .AddAdditionalAssemblies(typeof(BlazorDemos.Pages.Index).Assembly)
    .AddInteractiveServerRenderMode();
app.MapControllers();
app.Run();
