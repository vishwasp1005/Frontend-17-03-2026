using CMSFrontend.Models;
using CMSFrontend.Services;
using Microsoft.AspNetCore.Mvc;

namespace CMSFrontend.Controllers
{
    public class AdminController : Controller
    {
        private readonly IApiService _apiService;

        public AdminController(IApiService apiService)
        {
            _apiService = apiService;
        }

        private bool IsAuthenticated()
        {
            var token = HttpContext.Session.GetString("AuthToken");
            return !string.IsNullOrEmpty(token);
        }

        public async Task<IActionResult> Index()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            try
            {
                var clinicInfo = await _apiService.GetClinicInfoAsync();
                return View(clinicInfo);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading clinic info: {ex.Message}";
                return View();
            }
        }

        public async Task<IActionResult> Users()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            try
            {
                var users = await _apiService.GetUsersAsync();
                return View(users);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading users: {ex.Message}";
                return View(new List<User>());
            }
        }

        public IActionResult CreateUser()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(AdminCreateUserRequest model)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var user = await _apiService.CreateUserAsync(model);
                TempData["Success"] = $"User '{user.Name}' created successfully!";
                return RedirectToAction("Users");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Failed to create user: {ex.Message}");
                return View(model);
            }
        }
    }
}
