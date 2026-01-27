using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class AnhSanPhamsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/AnhSanPhams?sanPhamId=5
        public ActionResult Index(int? sanPhamId)
        {
            if (sanPhamId == null)
            {
                TempData["Message"] = "Vui lòng chọn sản phẩm để quản lý ảnh.";
                return RedirectToAction("Index", "SanPhams");
            }

            var sanPham = db.SanPhams.Find(sanPhamId);
            if (sanPham == null) return HttpNotFound();

            ViewBag.SanPhamId = sanPhamId;
            ViewBag.TenSanPham = sanPham.TenSanPham;

            var images = db.AnhSanPhams.Where(a => a.SanPhamId == sanPhamId).ToList();
            return View(images);
        }

        // POST: Admin/AnhSanPhams/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(int sanPhamId, string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                var img = new AnhSanPham
                {
                    SanPhamId = sanPhamId,
                    DuongDan = url,
                    LaAnhChinh = false
                };
                db.AnhSanPhams.Add(img);
                db.SaveChanges();
            }
            return RedirectToAction("Index", new { sanPhamId = sanPhamId });
        }

        // GET: Admin/AnhSanPhams/Delete/5
        public ActionResult Delete(int? id)
        {
             if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
             var img = db.AnhSanPhams.Find(id);
             if (img == null) return HttpNotFound();
             
             int spId = img.SanPhamId;
             db.AnhSanPhams.Remove(img);
             db.SaveChanges();
             
             return RedirectToAction("Index", new { sanPhamId = spId });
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
