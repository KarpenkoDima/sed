using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;

using Sed.Web.Components;

using Microsoft.EntityFrameworkCore;
using Sed.Infrastructure.Persistence;
using Sed.Infrastructure.Storage;
using Sed.Application.Storage;

// The order of the lines metters^ headers first, then UseAuH then UseAuZ

var builder = WebApplication.CreateBuilder(args);

// Azure get HTTPS itself and pass to us HTTP. There are headers messaging real address.
// ForwardedHeaders: without this the site constructs return address http://, 
// Microsoft refus it (error AADSTS50011) and the enter does not work
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// Enter thought Microsoft Entra ID
builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"));
builder.Services.AddControllersWithViews().AddMicrosoftIdentityUI();

// Pages are required to be entered, unless another option is explicitly required.
builder.Services.AddAuthorization(FileOptions =>
    FileOptions.FallbackPolicy = FileOptions.DefaultPolicy);
builder.Services.AddCascadingAuthenticationState();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<SedDbContext>(options =>
	options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddSingleton<IFileStorage>(_ => new LocalFileStorage(builder.Configuration["Storage:LocalPath"] 
			?? "/tmp/sed-files"));


var app = builder.Build();

using(var scope = app.Services.CreateScope())
{
   scope.ServiceProvider.GetRequiredService<SedDbContext>().Database.Migrate();
}

app.UseForwardedHeaders(); // First in pipeline

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
