using System;
using System.Linq;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class TrackingController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Tracking
        public ActionResult Index()
        {
            return View();
        }

        // POST: Tracking/Search
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Search(int? orderId, string phone)
        {
            if (orderId == null || string.IsNullOrEmpty(phone))
            {
                ModelState.AddModelError("", "Vui lòng nhập Mã đơn hàng và Số điện thoại.");
                return View("Index");
            }

            var order = db.DonHangs
                .Include("ChiTietDonHangs")
                .Include("ChiTietDonHangs.SanPham")
                .FirstOrDefault(d => d.Id == orderId && d.SoDienThoai == phone);

            if (order == null)
            {
                ViewBag.Error = "Không tìm thấy đơn hàng hoặc số điện thoại không khớp.";
                return View("Index");
            }

            return View("Result", order);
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
