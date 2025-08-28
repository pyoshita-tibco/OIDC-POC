using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OAuthPOC.Models;
using System.Diagnostics;

namespace OAuthPOC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [Authorize]
        public IActionResult Secure()
        {
            ViewBag.UserName = User.Identity?.Name ?? "Unknown User";
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Token()
        {
            var accessToken = await HttpContext.GetTokenAsync("access_token");
            var idToken = await HttpContext.GetTokenAsync("id_token");

            ViewBag.AccessToken = accessToken;
            ViewBag.IdToken = idToken;

            return View();
        }

        [Authorize]
        public IActionResult Profile()
        {
            var claims = User.Claims
                .Select(c => new ClaimViewModel { Type = c.Type, Value = c.Value })
                .ToList();

            return View(claims);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
