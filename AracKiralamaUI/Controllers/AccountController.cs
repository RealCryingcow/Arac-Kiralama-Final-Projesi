using System.Net.Http.Json;
using System.Security.Claims;
using AracKiralamaUI.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaUI.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null, bool expired = false)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            if (expired)
                ViewBag.Info = "Oturumunuzun süresi doldu, lütfen tekrar giriş yapın.";
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("api");
            HttpResponseMessage response;
            try
            {
                response = await client.PostAsJsonAsync("api/auth/login", new { model.Email, model.Password });
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "API'ye ulaşılamıyor. AracKiralamaAPI projesinin çalıştığından emin olun.");
                return View(model);
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadFromJsonAsync<ApiMessage>();
                ModelState.AddModelError(string.Empty, error?.Text ?? "Giriş başarısız.");
                return View(model);
            }

            var token = await response.Content.ReadFromJsonAsync<TokenResponse>();
            await SignInAsync(token!, model.RememberMe);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);
            if (token!.Roles.Contains(Roles.Admin) || token.Roles.Contains(Roles.Staff))
                return RedirectToAction("Index", "Dashboard");
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("api");
            HttpResponseMessage response;
            try
            {
                response = await client.PostAsJsonAsync("api/auth/register", new
                {
                    model.FullName,
                    model.Email,
                    model.PhoneNumber,
                    model.BirthDate,
                    model.LicenseDate,
                    model.DriverLicenseNo,
                    model.Password
                });
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "API'ye ulaşılamıyor. AracKiralamaAPI projesinin çalıştığından emin olun.");
                return View(model);
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadFromJsonAsync<ApiMessage>();
                ModelState.AddModelError(string.Empty, error?.Text ?? "Kayıt başarısız.");
                return View(model);
            }

            var token = await response.Content.ReadFromJsonAsync<TokenResponse>();
            await SignInAsync(token!, false);
            TempData["Success"] = $"Hoş geldiniz {token!.FullName}! Üyeliğiniz oluşturuldu.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Expired()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login), new { expired = true });
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        private async Task SignInAsync(TokenResponse token, bool persistent)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, token.UserId),
                new(ClaimTypes.Name, token.FullName),
                new(ClaimTypes.Email, token.Email),
                new("access_token", token.Token)
            };
            claims.AddRange(token.Roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties
                {
                    IsPersistent = persistent,
                    ExpiresUtc = DateTime.SpecifyKind(token.Expiration, DateTimeKind.Utc)
                });
        }
    }
}
