using CMSFrontend.Models;
using CMSFrontend.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CMSFrontend.Controllers
{
    public class PatientController : Controller
    {
        private readonly IApiService _apiService;

        public PatientController(IApiService apiService)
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
                var appointments = await _apiService.GetMyAppointmentsAsync();
                return View(appointments);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading appointments: {ex.Message}";
                return View(new List<Appointment>());
            }
        }

        //public IActionResult BookAppointment()
        //{
        //    if (!IsAuthenticated())
        //        return RedirectToAction("Login", "Auth");

        //    return View();
        //}
        public IActionResult BookAppointment()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            return View(new BookAppointmentViewModel());
        }

        //[HttpPost]
        //public async Task<IActionResult> BookAppointment(BookAppointmentRequest model)
        //{
        //    if (!IsAuthenticated())
        //        return RedirectToAction("Login", "Auth");

        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            return View(model);
        //        }

        //        var appointment = await _apiService.BookAppointmentAsync(model);
        //        TempData["Success"] = "Appointment booked successfully!";
        //        return RedirectToAction("Index");
        //    }
        //    catch (Exception ex)
        //    {
        //        ModelState.AddModelError("", $"Failed to book appointment: {ex.Message}");
        //        return View(model);
        //    }
        //}


        [HttpPost]
        public async Task<IActionResult> BookAppointment(BookAppointmentViewModel model)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var request = new BookAppointmentRequest
                {
                    AppointmentDate = model.AppointmentDate.ToString("yyyy-MM-dd"),
                    TimeSlot = model.TimeSlot
                };

                // 🔥 DEBUG (optional, remove later)
                Console.WriteLine(JsonConvert.SerializeObject(request));

                var appointment = await _apiService.BookAppointmentAsync(request);

                TempData["Success"] = "Appointment booked successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Failed to book appointment: {ex.Message}");
                return View(model);
            }
        }
        public async Task<IActionResult> Details(string id)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            try
            {
                var appointment = await _apiService.GetAppointmentAsync(id);
                return View(appointment);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading appointment: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> MyPrescriptions()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            try
            {
                var prescriptions = await _apiService.GetMyPrescriptionsAsync();
                return View(prescriptions);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading prescriptions: {ex.Message}";
                return View(new List<Prescription>());
            }
        }

        public async Task<IActionResult> MyReports()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            try
            {
                var reports = await _apiService.GetMyReportsAsync();
                return View(reports);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading reports: {ex.Message}";
                return View(new List<Report>());
            }
        }
    }
}
