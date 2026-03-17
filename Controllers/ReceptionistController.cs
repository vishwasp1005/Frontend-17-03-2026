//using CMSFrontend.Models;
//using CMSFrontend.Services;
//using Microsoft.AspNetCore.Mvc;

//namespace CMSFrontend.Controllers
//{
//    public class ReceptionistController : Controller
//    {
//        private readonly IApiService _apiService;

//        public ReceptionistController(IApiService apiService)
//        {
//            _apiService = apiService;
//        }

//        private bool IsAuthenticated()
//        {
//            var token = HttpContext.Session.GetString("AuthToken");
//            return !string.IsNullOrEmpty(token);
//        }

//        public async Task<IActionResult> Index(string date)
//        {
//            if (!IsAuthenticated())
//                return RedirectToAction("Login", "Auth");

//            try
//            {
//                if (string.IsNullOrEmpty(date))
//                {
//                    date = DateTime.Now.ToString("yyyy-MM-dd");
//                }

//                ViewBag.SelectedDate = date;
//                var queue = await _apiService.GetDailyQueueAsync(date);
//                return View(queue);
//            }
//            catch (Exception ex)
//            {
//                ViewBag.Error = $"Error loading queue: {ex.Message}";
//                return View(new List<QueueEntry>());
//            }
//        }

//        [HttpPost]
//        public async Task<IActionResult> UpdateStatus(string queueId, string status)
//        {
//            if (!IsAuthenticated())
//                return RedirectToAction("Login", "Auth");

//            try
//            {
//                var request = new QueueUpdateRequest { Status = status };
//                var success = await _apiService.UpdateQueueStatusAsync(queueId, request);

//                if (success)
//                {
//                    TempData["Success"] = "Queue status updated successfully!";
//                }
//                else
//                {
//                    TempData["Error"] = "Failed to update queue status";
//                }

//                return RedirectToAction("Index");
//            }
//            catch (Exception ex)
//            {
//                TempData["Error"] = $"Error: {ex.Message}";
//                return RedirectToAction("Index");
//            }
//        }
//    }
//}


using CMSFrontend.Models;
using CMSFrontend.Services;
using Microsoft.AspNetCore.Mvc;

namespace CMSFrontend.Controllers
{
    public class ReceptionistController : Controller
    {
        private readonly IApiService _apiService;

        public ReceptionistController(IApiService apiService)
        {
            _apiService = apiService;
        }

        private bool IsAuthenticated()
        {
            var token = HttpContext.Session.GetString("AuthToken");
            return !string.IsNullOrEmpty(token);
        }

        public async Task<IActionResult> Index(string date)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            try
            {
                if (string.IsNullOrEmpty(date))
                    date = DateTime.Now.ToString("yyyy-MM-dd");

                ViewBag.SelectedDate = date;

                var queue = await _apiService.GetDailyQueueAsync(date);
                return View(queue);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading queue: {ex.Message}";
                return View(new List<QueueEntry>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(string queueId, string status)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            try
            {
                // Use the string from the form directly without mutation
                var request = new QueueUpdateRequest
                {
                    Status = status
                };

                var success = await _apiService.UpdateQueueStatusAsync(queueId, request);

                if (success)
                    TempData["Success"] = "Queue status updated!";
                else
                    TempData["Error"] = "Failed to update queue";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
        [HttpGet]
        public async Task<IActionResult> TvDisplay(string date)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Login", "Auth");

            if (string.IsNullOrEmpty(date))
                date = DateTime.Now.ToString("yyyy-MM-dd");

            ViewBag.SelectedDate = date;

            try
            {
                var queue = await _apiService.GetDailyQueueAsync(date);
                return View(queue);
            }
            catch
            {
                return View(new List<QueueEntry>());
            }
        }
    }
}