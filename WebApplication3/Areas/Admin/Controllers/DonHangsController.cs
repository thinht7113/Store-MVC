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
    public class DonHangsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/DonHangs
        public ActionResult Index()
        {
            var donHangs = db.DonHangs.Include(d => d.NguoiDung).OrderByDescending(d => d.NgayDat);
            return View(donHangs.ToList());
        }

        // GET: Admin/DonHangs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DonHang donHang = db.DonHangs.Include(d => d.ChiTietDonHangs.Select(ct => ct.SanPham)).FirstOrDefault(d => d.Id == id);
            if (donHang == null)
            {
                return HttpNotFound();
            }
            return View(donHang);
        }

        // POST: Admin/DonHangs/UpdateStatus (Generic)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int id, int status)
        {
             var donHang = db.DonHangs.Find(id);
             if (donHang != null)
             {
                 donHang.TrangThai = status;
                 db.SaveChanges();
             }
             return RedirectToAction("Details", new { id = id });
        }

        // Actions for Specific Statuses
        public ActionResult XacNhan(int id)
        {
            var dh = db.DonHangs.Find(id);
            if(dh != null && dh.TrangThai == 1) { dh.TrangThai = 2; db.SaveChanges(); }
            return RedirectToAction("Index");
        }

        public ActionResult DangGiao(int id)
        {
            var dh = db.DonHangs.Find(id);
            if (dh != null && dh.TrangThai == 2) { dh.TrangThai = 3; db.SaveChanges(); }
            return RedirectToAction("Index");
        }

        public ActionResult HoanThanh(int id)
        {
            var dh = db.DonHangs.Find(id);
            if (dh != null && dh.TrangThai == 3) { dh.TrangThai = 4; db.SaveChanges(); }
            return RedirectToAction("Index");
        }

        public ActionResult Huy(int id)
        {
            var dh = db.DonHangs.Find(id);
            if (dh != null && dh.TrangThai < 3) { dh.TrangThai = 5; db.SaveChanges(); } // Can only cancel if not shipping/completed
            return RedirectToAction("Index");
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
