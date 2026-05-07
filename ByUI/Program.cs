using By.Business.Ayarlar; 
using By.Business.Geneller;
using By.Business.Kullanicilar; 
using By.DataAccess;
using By.Entities.Ayarlar;  
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models; 
using ByUI.Services.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using ByUI.Services;
using DevExpress.Blazor.Reporting; 
using By.Business.Managers;
using By.Business.Personeller;
using By.Business.ApiService.Services;
using By.Business.ApiService;
using By.Business.CamSiparis;
using By.Business.Faturalar;
using By.Business.Plasiyer;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddDevExpressBlazor(options => {
    options.BootstrapVersion = DevExpress.Blazor.BootstrapVersion.v5;
    options.SizeMode = DevExpress.Blazor.SizeMode.Medium;
});
builder.Services.AddDevExpressServerSideBlazorReportViewer();
builder.Services.AddDevExpressBlazorReporting();
 

var siteAyar = builder.Configuration.GetSection("SiteAyar").Get<SiteAyarModel>();
var conString = builder.Configuration.GetConnectionString("programconnection");
var mikroConString = builder.Configuration.GetConnectionString("mikroconnection");

builder.Services.AddSingleton<ConnectionStringModel>(s => new ConnectionStringModel() { ConString = conString });
builder.Services.AddSingleton<MikroConnectionStringModel>(s => new MikroConnectionStringModel() { ConString = mikroConString });

builder.Services.AddSingleton<SiteAyarManager>(s => new SiteAyarManager(siteAyar));
builder.Services.AddSingleton<DatabaseOlustur>(s => new DatabaseOlustur(conString));

builder.Services.AddScoped<IMikroSqlConnectionFactory, MikroSqlConnectionFactory>();

builder.Services.AddScoped<ILogManager, FileLogger>();
builder.Services.AddScoped<IKullaniciService, KullaniciService>();
builder.Services.AddScoped<IAyarService, AyarService>();
builder.Services.AddScoped<IGenelService, GenelService>();  
builder.Services.AddScoped<ISubeService, SubeService>();  
builder.Services.AddScoped<IPersonelService, PersonelService>();   
builder.Services.AddScoped<IKullaniciIzinService, KullaniciIzinService>();  
builder.Services.AddScoped<IFaturaRaporService, FaturaRaporService>();
//builder.Services.AddScoped<IEtiketService, EtiketService>();
//builder.Services.AddScoped<IEtiketHareketService, EtiketHareketService>();
builder.Services.AddScoped<IFaturaService, FaturaService>();
builder.Services.AddScoped<IFaturaHareketService, FaturaHareketService>();
builder.Services.AddScoped<UzakManager>();
builder.Services.AddScoped<FaturaManager>();

builder.Services.AddScoped<ISatisSiparisService, SatisSiparisService>();
builder.Services.AddScoped<ISatisSiparisHareketService, SatisSiparisHareketService>();
builder.Services.AddScoped<IYazdirmaDizayniService, YazdirmaDizayniService>();
builder.Services.AddScoped<IFaturaSorguService, FaturaSorguService>();

// Plasiyer (Mikro <-> Site) entegrasyon servisleri
builder.Services.AddScoped<ICariService, CariService>();
builder.Services.AddScoped<ICariBakiyeService, CariBakiyeService>();
builder.Services.AddScoped<IStokService, StokService>();
builder.Services.AddScoped<IStokFiyatService, StokFiyatService>();
builder.Services.AddScoped<IStokMiktarService, StokMiktarService>();
builder.Services.AddScoped<IDepoService, DepoService>();
builder.Services.AddScoped<ISiparisService, SiparisService>();
builder.Services.AddScoped<ISiparisHareketService, SiparisHareketService>();

string camSipEvrakSeri = builder.Configuration.GetValue<string>("CamSiparis:EvrakSeri") ?? "S";
builder.Services.AddScoped<SatisSiparisManager>(s =>
    new SatisSiparisManager(
        s.GetRequiredService<ISatisSiparisService>(),
        s.GetRequiredService<ISatisSiparisHareketService>(),
        s.GetRequiredService<IYazdirmaDizayniService>(),
        s.GetRequiredService<IMikroSqlConnectionFactory>(),
        s.GetRequiredService<ApiGenelService>(),
        camSipEvrakSeri));
 

builder.Services.AddScoped<IMyReport, MyReport>();


builder.Services.AddScoped<ProtectedLocalStorage>();
builder.Services.AddScoped<ProtectedSessionStorage>();
builder.Services.AddScoped<AuthenticationStateProvider, ByAuthService>();
builder.Services.AddScoped<AccountManager>();
string bsToken = builder.Configuration.GetValue<string>("BasicToken:Token");
string firUrl = builder.Configuration.GetValue<string>("BasicToken:FirmaUrl");
string bsTokenCanli = builder.Configuration.GetValue<string>("BasicToken:CanliToken");
string firUrlCanli = builder.Configuration.GetValue<string>("BasicToken:CanliFirmaUrl");

//builder.Services.AddScoped<ApiDbService>(s => new ApiDbService(new BaseApiService(firUrl, bsToken)));
builder.Services.AddScoped<ApiGenelService>( s=> new ApiGenelService(new BaseApiService(firUrl, bsToken)));
builder.Services.AddScoped<ApiDbService>( s=> new ApiDbService(new BaseApiService(firUrlCanli, bsTokenCanli)));
 


builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();


builder.WebHost.UseWebRoot("wwwroot");
builder.WebHost.UseStaticWebAssets();
builder.Services.AddAuthenticationCore();
builder.Services.AddAuthorizationCore();
builder.Services.AddHttpContextAccessor();
var app = builder.Build();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseRequestLocalization("tr");

app.MapBlazorHub();
app.MapControllers();
app.MapFallbackToPage("/_Host");
  
app.Run();