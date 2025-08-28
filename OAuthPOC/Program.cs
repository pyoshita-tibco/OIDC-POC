using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

var builder = WebApplication.CreateBuilder(args);

// Load Auth0 settings
var domain = builder.Configuration["Auth0:Domain"];
var clientId = builder.Configuration["Auth0:ClientId"];
var clientSecret = builder.Configuration["Auth0:ClientSecret"];
var audience = builder.Configuration["Auth0:Audience"];
var callbackPath = builder.Configuration["Auth0:CallbackPath"] ?? "/signin-oidc";

// Add MVC
builder.Services.AddControllersWithViews();

// ✅ Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = "Auth0"; // for UI login
})
.AddCookie() // For UI session
.AddOpenIdConnect("Auth0", options =>
{
    options.Authority = $"https://{domain}";
    options.ClientId = clientId;
    options.ClientSecret = clientSecret;
    options.CallbackPath = callbackPath;

    // OIDC authorization code flow
    options.ResponseType = OpenIdConnectResponseType.Code;
    options.SaveTokens = true;

    // Request essential claims
    options.Scope.Clear();
    options.Scope.Add("openid");
    options.Scope.Add("profile");
    options.Scope.Add("email");

    // Add audience if set (for API token)
    options.Events = new OpenIdConnectEvents
    {
        OnRedirectToIdentityProvider = context =>
        {
            if (!string.IsNullOrEmpty(audience))
            {
                context.ProtocolMessage.SetParameter("audience", audience);
            }
            return Task.CompletedTask;
        }
    };

    // ✅ Ensure Name claim works in Razor UI
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        NameClaimType = "name",
        RoleClaimType = "role"
    };
})

// ✅ For API calls using Bearer token
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.Authority = $"https://{domain}";
    options.Audience = audience;
});

builder.Services.AddAuthorization();

var app = builder.Build();

// Middlewares
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// ✅ Order matters
app.UseAuthentication();
app.UseAuthorization();

// Routing
app.MapControllers(); // API controllers
app.MapDefaultControllerRoute(); // MVC

app.Run();
