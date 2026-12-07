using BlazorDemos.Shared;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Syncfusion.Blazor;
using Syncfusion.Blazor.Popups;
using Syncfusion.Licensing;
using System;
using System.Globalization;
using System.Net.Http;
using Syncfusion.Telemetry;
using AIAssistViewAzureAI.Components.Services;

var licenseKey = "";
// Optional: supply the Syncfusion license key at build time with /p:SyncfusionLicenseKey=<key>.
// The browser has no environment variables, so the key is compiled into the client assembly.
foreach (var metadata in System.Reflection.CustomAttributeExtensions.GetCustomAttributes<System.Reflection.AssemblyMetadataAttribute>(typeof(Program).Assembly))
{
    if (metadata.Key == "SyncfusionLicenseKey" && !string.IsNullOrWhiteSpace(metadata.Value))
    {
        licenseKey = metadata.Value;
    }
}
SyncfusionLicenseProvider.RegisterLicense(licenseKey);
Telemetry.Disable();
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<SfDialogService>();
builder.Services.AddScoped<SampleService>();
builder.Services.AddSingleton<DeviceMode>();
builder.Services.AddSyncfusionBlazor();

#region Localization
// Register the Syncfusion locale service to customize the  SyncfusionBlazor component locale culture
builder.Services.AddSingleton(typeof(ISyncfusionStringLocalizer), typeof(SyncfusionLocalizer));

// Set the default culture of the application
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");

// Get the modified culture from culture switcher
var host = builder.Build();
var jsInterop = host.Services.GetRequiredService<IJSRuntime>();
var result = await jsInterop.InvokeAsync<string>("cultureInfo.get");
if (result != null)
{
    // Set the culture from culture switcher
    var culture = new CultureInfo(result);
    CultureInfo.DefaultThreadCurrentCulture = culture;
    CultureInfo.DefaultThreadCurrentUICulture = culture;
}
#endregion

await builder.Build().RunAsync();
