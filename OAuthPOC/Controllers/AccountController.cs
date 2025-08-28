using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

public class AccountController : Controller
{
    public IActionResult Login(string returnUrl = "/")
    {
        return Challenge(new AuthenticationProperties
        {
            RedirectUri = returnUrl,
            Parameters = { { "prompt", "login" } } // ✅ Forces Auth0 to ask IdP (Google) to reauthenticate
        }, "Auth0");
    }


    public IActionResult Logout()
    {
        var domain = "dev-0rqim7cclgl2wrdh.us.auth0.com"; // Auth0 domain
        var clientId = "xHWEc5k8KNYa4Z8uT9ViISeIaVVnYlev"; // Auth0 client ID

        // Redirect URL after logout (change if needed)
        var returnTo = Url.Action("Index", "Home", null, Request.Scheme);

        var logoutUrl = $"https://{domain}/v2/logout?client_id={clientId}&returnTo={Uri.EscapeDataString(returnTo)}";

        return SignOut(new AuthenticationProperties
        {
            RedirectUri = logoutUrl,
            Parameters = { { "prompt", "login" } } // Optional: force prompt next time
        },
        CookieAuthenticationDefaults.AuthenticationScheme,
        "Auth0");
    }

}
