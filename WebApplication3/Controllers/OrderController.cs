using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class OrderController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: /Order/Tracking
        public ActionResult Tracking()
        {
            return View();
        }

        // POST: /Order/Tracking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Tracking(int? orderId, string phoneNumber)
        {
            if (orderId == null || string.IsNullOrWhiteSpace(phoneNumber))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ Mã đơn hàng và Số điện thoại.";
                return View();
            }

            // Clean phone number (remove spaces)
            phoneNumber = phoneNumber.Trim().Replace(" ", "");

            var order = db.DonHangs
                .Include(d => d.ChiTietDonHangs.Select(c => c.SanPham))
                .Include(d => d.NguoiDung)
                .FirstOrDefault(d => d.Id == orderId && d.SoDienThoai.Contains(phoneNumber));

            if (order == null)
            {
                ViewBag.Error = "Không tìm thấy đơn hàng hoặc số điện thoại không trùng khớp.";
                return View();
            }

            return View("TrackingResult", order);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
