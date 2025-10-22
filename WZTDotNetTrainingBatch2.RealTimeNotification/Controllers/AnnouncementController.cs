using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using WZTDotNetTrainingBatch2.RealTimeNotification.Hubs;

namespace WZTDotNetTrainingBatch2.RealTimeNotification.Controllers
{
    public class AnnouncementController : Controller
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public AnnouncementController(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SendAsync(AnnouncementRequestModel request)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveAnnouncement", request.Title, request.Content);
            return RedirectToAction("Index", "Announcement");

        }
    }
    public class AnnouncementRequestModel
    {
        public string Title { get; set; }
        public string Content { get; set; } 
    }
}
