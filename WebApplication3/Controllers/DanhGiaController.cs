using Microsoft.AspNet.Identity;
using System;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class DanhGiaController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Submit(int sanPhamId, int soSao, string noiDung)
        {
            if (soSao < 1 || soSao > 5) soSao = 5;
            if (string.IsNullOrWhiteSpace(noiDung))
            {
                TempData["Error"] = "Vui lòng nhập nội dung đánh giá.";
                return RedirectToAction("Details", "Products", new { id = sanPhamId });
            }

            var review = new BinhLuan
            {
                SanPhamId = sanPhamId,
                NguoiDungId = User.Identity.GetUserId(),
                SoSao = soSao,
                NoiDung = noiDung,
                NgayTao = DateTime.Now,
                DaDuyet = false // Require Admin Approval
            };

            db.BinhLuans.Add(review);
            db.SaveChanges();

            TempData["Success"] = "Cảm ơn bạn đã đánh giá sản phẩm!";
            return RedirectToAction("Details", "Products", new { id = sanPhamId });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
