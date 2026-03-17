using CMSFrontend.Models;
using CMSFrontend.Services;
using Microsoft.AspNetCore.Mvc;

namespace CMSFrontend.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IApiService _apiService;

        public DoctorController(IApiService apiService)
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
                var queue = await _apiService.GetDoctorQueueAsync();

                var filteredQueue = queue
                    .Where(q => q.Status == "in_progress")
                    .ToList();

                return View(filteredQueue);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading queue: {ex.Message}";
                return View(new List<DoctorQueueItem>());
            }
        }

        [HttpGet]
        public IActionResult AddPrescription(string appointmentId)
        {
            var model = new AddPrescriptionRequest
            {
                Medicines = new List<PrescriptionMedicine>
        {
            new PrescriptionMedicine()
        }
            };

            ViewBag.AppointmentId = appointmentId;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddPrescription(string appointmentId, AddPrescriptionRequest model)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.AppointmentId = appointmentId;
                    return View(model);
                }

                var success = await _apiService.AddPrescriptionAsync(appointmentId, model);

                if (success)
                {
                    TempData["Success"] = "Prescription added successfully!";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "Failed to add prescription");
                ViewBag.AppointmentId = appointmentId;
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                ViewBag.AppointmentId = appointmentId;
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult AddReport(string appointmentId)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            var model = new AddReportRequest
            {
                AppointmentId = appointmentId
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddReport(AddReportRequest model)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            try
            {
                if (!ModelState.IsValid)
                    return View(model);


                var success = await _apiService.AddReportAsync(model.AppointmentId, model);

                if (success)
                {
                    TempData["Success"] = "Report added successfully!";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "Failed to add report");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error adding report: {ex.Message}");
                return View(model);
            }
        }
    }
    }
    