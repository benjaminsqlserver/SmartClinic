using Radzen;
using SmartClinic.Server.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.ModelBuilder;
using Microsoft.AspNetCore.OData;
using SmartClinic.Server.Data;
using Microsoft.AspNetCore.Identity;
using SmartClinic.Server.Models;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents().AddHubOptions(options => options.MaximumReceiveMessageSize = 10 * 1024 * 1024).AddInteractiveWebAssemblyComponents();
builder.Services.AddControllers();
builder.Services.AddRadzenComponents();
builder.Services.AddRadzenCookieThemeService(options =>
{
    options.Name = "SmartClinicTheme";
    options.Duration = TimeSpan.FromDays(365);
});
builder.Services.AddHttpClient();
builder.Services.AddScoped<SmartClinic.Server.SmartClinicDBService>();
builder.Services.AddDbContext<SmartClinic.Server.Data.SmartClinicDBContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("SmartClinicDBConnection"));
});
builder.Services.AddControllers().AddOData(opt =>
{
    var oDataBuilderSmartClinicDB = new ODataConventionModelBuilder();
    oDataBuilderSmartClinicDB.EntitySet<SmartClinic.Server.Models.SmartClinicDB.HepzibenApp>("HepzibenApps");
    oDataBuilderSmartClinicDB.EntitySet<SmartClinic.Server.Models.SmartClinicDB.BloodGroup>("BloodGroups");
    oDataBuilderSmartClinicDB.EntitySet<SmartClinic.Server.Models.SmartClinicDB.Country>("Countries");
    oDataBuilderSmartClinicDB.EntitySet<SmartClinic.Server.Models.SmartClinicDB.EmergencyContactRelationship>("EmergencyContactRelationships");
    oDataBuilderSmartClinicDB.EntitySet<SmartClinic.Server.Models.SmartClinicDB.Genotype>("Genotypes");
    oDataBuilderSmartClinicDB.EntitySet<SmartClinic.Server.Models.SmartClinicDB.Gender>("Genders");
    oDataBuilderSmartClinicDB.EntitySet<SmartClinic.Server.Models.SmartClinicDB.InsuranceProvider>("InsuranceProviders");
    oDataBuilderSmartClinicDB.EntitySet<SmartClinic.Server.Models.SmartClinicDB.MaritalStatus>("MaritalStatuses");
    oDataBuilderSmartClinicDB.EntitySet<SmartClinic.Server.Models.SmartClinicDB.Occupation>("Occupations");
    oDataBuilderSmartClinicDB.EntitySet<SmartClinic.Server.Models.SmartClinicDB.Patient>("Patients");
    oDataBuilderSmartClinicDB.EntitySet<SmartClinic.Server.Models.SmartClinicDB.State>("States");
    opt.AddRouteComponents("odata/SmartClinicDB", oDataBuilderSmartClinicDB.GetEdmModel()).Count().Filter().OrderBy().Expand().Select().SetMaxTop(null).TimeZone = TimeZoneInfo.Utc;
});
builder.Services.AddScoped<SmartClinic.Client.SmartClinicDBService>();
builder.Services.AddHttpClient("SmartClinic.Server").ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { UseCookies = false }).AddHeaderPropagation(o => o.Headers.Add("Cookie"));
builder.Services.AddHeaderPropagation(o => o.Headers.Add("Cookie"));
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddScoped<SmartClinic.Client.SecurityService>();
builder.Services.AddDbContext<ApplicationIdentityDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("SmartClinicDBConnection"));
});
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>().AddEntityFrameworkStores<ApplicationIdentityDbContext>().AddDefaultTokenProviders();
builder.Services.AddTransient<IUserStore<ApplicationUser>, MultiTenancyUserStore>();
builder.Services.AddControllers().AddOData(o =>
{
    var oDataBuilder = new ODataConventionModelBuilder();
    oDataBuilder.EntitySet<ApplicationUser>("ApplicationUsers");
    var usersType = oDataBuilder.StructuralTypes.First(x => x.ClrType == typeof(ApplicationUser));
    usersType.AddProperty(typeof(ApplicationUser).GetProperty(nameof(ApplicationUser.Password)));
    usersType.AddProperty(typeof(ApplicationUser).GetProperty(nameof(ApplicationUser.ConfirmPassword)));
    oDataBuilder.EntitySet<ApplicationRole>("ApplicationRoles");
    oDataBuilder.EntitySet<ApplicationTenant>("ApplicationTenants");
    o.AddRouteComponents("odata/Identity", oDataBuilder.GetEdmModel()).Count().Filter().OrderBy().Expand().Select().SetMaxTop(null).TimeZone = TimeZoneInfo.Utc;
});
builder.Services.AddScoped<AuthenticationStateProvider, SmartClinic.Client.ApplicationAuthenticationStateProvider>();
var app = builder.Build();
var forwardingOptions = new ForwardedHeadersOptions()
{
    ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto
};
forwardingOptions.KnownIPNetworks.Clear();
forwardingOptions.KnownProxies.Clear();
app.UseForwardedHeaders(forwardingOptions);
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found");
app.UseHttpsRedirection();
app.MapControllers();
app.UseHeaderPropagation();
app.MapStaticAssets();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode().AddInteractiveWebAssemblyRenderMode().AddAdditionalAssemblies(typeof(SmartClinic.Client._Imports).Assembly);
app.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationIdentityDbContext>().Database.Migrate();
app.Services.CreateScope().ServiceProvider.GetRequiredService<ApplicationIdentityDbContext>().SeedTenantsAdmin().Wait();
app.Run();