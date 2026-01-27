using System;
using System.Linq;
using System.Web.Mvc;
using WebApplication3.Models;
using WebApplication3.Helpers;

namespace WebApplication3.Controllers
{
    public class PaymentController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Payment/Gateway
        public ActionResult Gateway(int orderId, string method)
        {
            var order = db.DonHangs.Find(orderId);
            if (order == null) return HttpNotFound();
            
            // Validate ownership
            if (User.Identity.IsAuthenticated && order.NguoiDungId != Microsoft.AspNet.Identity.IdentityExtensions.GetUserId(User.Identity))
            {
                 return new HttpStatusCodeResult(System.Net.HttpStatusCode.Forbidden);
            }

            ViewBag.Method = method;
            ViewBag.Config = ConfigHelper.GetConfig();
            
            return View(order);
        }

        // POST: Payment/ConfirmPayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmPayment(int orderId)
        {
            var order = db.DonHangs.Find(orderId);
            if (order != null)
            {
                order.DaThanhToan = true;
                order.TrangThai = 1; // Đã xác nhận (vì đã thanh toán)
                db.SaveChanges();
                return RedirectToAction("OrderSuccess", "GioHang", new { id = order.Id });
            }
            return RedirectToAction("Index", "Home");
        }
        
        // POST: Payment/CheckStatus (For AJAX polling)
        [HttpPost]
        public ActionResult CheckStatus(int orderId)
        {
             var order = db.DonHangs.Find(orderId);
             if (order != null && order.DaThanhToan)
             {
                 return Json(new { success = true });
             }
             return Json(new { success = false });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
