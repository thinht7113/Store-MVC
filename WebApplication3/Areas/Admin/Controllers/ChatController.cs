using System;
using System.Linq;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ChatController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/Chat
        public ActionResult Index()
        {
            // Get list of unique senders (excluding Admin itself)
            var sessions = db.ChatMessages
                .Where(m => m.SenderId != "Admin")
                .GroupBy(m => new { m.SenderId, m.SenderName })
                .Select(g => new ChatSessionViewModel
                {
                    SenderId = g.Key.SenderId,
                    SenderName = g.Key.SenderName,
                    LastMessage = g.OrderByDescending(m => m.Timestamp).FirstOrDefault().Message,
                    LastTime = g.OrderByDescending(m => m.Timestamp).FirstOrDefault().Timestamp,
                    UnreadCount = g.Count(m => !m.IsRead && m.ReceiverId == "Admin")
                })
                .OrderByDescending(s => s.LastTime)
                .ToList();

            return View(sessions);
        }

        // GET: Admin/Chat/History?senderId=...
        public ActionResult GetHistory(string senderId)
        {
            var messages = db.ChatMessages
                .Where(m => m.SenderId == senderId || m.ReceiverId == senderId)
                .OrderBy(m => m.Timestamp)
                .ToList();
            
            // Mark as read
            var unread = messages.Where(m => !m.IsRead && m.ReceiverId == "Admin").ToList();
            if (unread.Any())
            {
                foreach (var m in unread) m.IsRead = true;
                db.SaveChanges();
            }

            return Json(messages.Select(m => new { 
                m.SenderId, 
                m.Message, 
                Time = m.Timestamp.ToString("HH:mm"),
                IsAdmin = m.SenderId == "Admin"
            }), JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }

    public class ChatSessionViewModel
    {
        public string SenderId { get; set; }
        public string SenderName { get; set; }
        public string LastMessage { get; set; }
        public DateTime LastTime { get; set; }
        public int UnreadCount { get; set; }
    }
}
