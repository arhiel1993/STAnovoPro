using MudBlazor;
using MudBlazor.Services;
using SAPbobsCOM;
using STAnovoPro.Components;
using MudExtensions.Services;
using STAnovoPro.Repository;
using STAnovoPro.Repository.Utils;
using STAnovoPro.Repository.OCRD;
using STAnovoPro.Repository.OSCL;
using STAnovoPro.Repository.OCLG;
using STAnovoPro.Repository.OWTQ;
using Microsoft.Extensions.DependencyInjection;
using STAnovoPro.Repository.OWTR;
using STAnovoPro.Repository.OQUT;
using STAnovoPro.Repository.ORDR;
using STAnovoPro.Repository.OINV;
using Blazored.LocalStorage;
using STAnovoPro.Models;
using Microsoft.Extensions.Options;
using STAnovoPro.Repository.ODLN;


var builder = WebApplication.CreateBuilder(args);
var Configuration = builder.Configuration;
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudExtensions();
builder.Services.AddBlazoredLocalStorage();
builder.Services.Configure<DataEnv>(Configuration.GetSection("DataEnv"));
builder.Services.AddSingleton(sp =>
{
    var options = sp.GetRequiredService<IOptions<DataEnv>>();
    return options.Value;
});

builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopRight;

    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.NewestOnTop = false;
    config.SnackbarConfiguration.ShowCloseIcon = true;
    config.SnackbarConfiguration.VisibleStateDuration = 10000;
    config.SnackbarConfiguration.HideTransitionDuration = 500;
    config.SnackbarConfiguration.ShowTransitionDuration = 500;
    config.SnackbarConfiguration.SnackbarVariant = Variant.Outlined;
});

builder.Services.AddScoped<ISAPCompanyService, SAPCompanyService>();
builder.Services.AddSingleton<ISAPUserService, SAPUserService>();
builder.Services.AddTransient<ISAPOSCLService, SAPOSCLService>();
builder.Services.AddTransient<ISAPOCLGService, SAPOCLGService>();
builder.Services.AddTransient<ISAPOCRDService, SAPOCRDService>();
builder.Services.AddTransient<ISAPOWTQService, SAPOWTQService>();
builder.Services.AddTransient<ISAPOWTRService, SAPOWTRService>();
builder.Services.AddTransient<ISAPUtilsService, SAPUtilsService>();
builder.Services.AddTransient<ISAPOQUTService, SAPOQUTService>();
builder.Services.AddTransient<ISAPORDRService, SAPORDRService>();
builder.Services.AddTransient<ISAPOINVService, SAPOINVService>();
builder.Services.AddTransient<ISAPODLNService, SAPODLNService>();
builder.Services.AddSingleton<IGeneralUtilsService, GeneralUtilsService>();
builder.Services.AddScoped<SLConnectionConfig>();
builder.Services.AddScoped<SLConnectionService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
