using CMSFrontend.Models;
using CMSFrontend.Services;
using Microsoft.AspNetCore.Mvc;

namespace CMSFrontend.Controllers
{
    public class AuthController : Controller
    {
        private readonly IApiService _apiService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthController(IApiService apiService, IHttpContextAccessor httpContextAccessor)
        {
            _apiService = apiService;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var response = await _apiService.LoginAsync(model);
                
                if (response?.Token != null)
                {
                    _apiService.SetToken(response.Token);
                    
                    // Store user info in session
                    HttpContext.Session.SetString("UserId", response.User.Id);
                    HttpContext.Session.SetString("UserName", response.User.Name);
                    HttpContext.Session.SetString("UserEmail", response.User.Email);
                    HttpContext.Session.SetString("UserRole", response.User.Role);
                    HttpContext.Session.SetString("ClinicId", response.User.ClinicId);
                    HttpContext.Session.SetString("ClinicName", response.User.ClinicName);
                    HttpContext.Session.SetString("ClinicCode", response.User.ClinicCode);

                    // Redirect based on role
                    return RedirectToDashboard(response.User.Role);
                }

                ModelState.AddModelError("", "Invalid email or password");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Login failed: {ex.Message}");
                return View(model);
            }
        }

        public IActionResult Logout()
        {
            _apiService.ClearToken();
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        private IActionResult RedirectToDashboard(string role)
        {
            return role switch
            {
                "admin" => RedirectToAction("Index", "Admin"),
                "doctor" => RedirectToAction("Index", "Doctor"),
                "receptionist" => RedirectToAction("Index", "Receptionist"),
                "patient" => RedirectToAction("Index", "Patient"),
                _ => RedirectToAction("Index", "Home")
            };
        }
    }
}
