using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    [Authorize]
    public class KhachHangController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: KhachHang (Profile Dashboard)
        public ActionResult Index()
        {
            var userId = User.Identity.GetUserId();
            var user = db.Users.Find(userId);
            return View(user);
        }

        // POST: Update Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatThongTin(string hoTen, string diaChi, string email, string soDienThoai)
        {
            var userId = User.Identity.GetUserId();
            var user = db.Users.Find(userId);
            if (user != null)
            {
                user.HoTen = hoTen;
                user.DiaChi = diaChi;
                user.Email = email; // Note: Changing email might require re-verification in a real app
                user.PhoneNumber = soDienThoai;
                
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "Cập nhật thông tin thành công!";
            }
            return RedirectToAction("Index");
        }

        // GET: My Orders
        public ActionResult DonHangCuaToi()
        {
            var userId = User.Identity.GetUserId();
            var donHangs = db.DonHangs.Where(d => d.NguoiDungId == userId).OrderByDescending(d => d.NgayDat).ToList();
            return View(donHangs);
        }

        // GET: Order Details
        public ActionResult ChiTietDonHang(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var userId = User.Identity.GetUserId();
            var donHang = db.DonHangs
                .Include(d => d.ChiTietDonHangs.Select(c => c.SanPham))
                .Include(d => d.NguoiDung)
                .FirstOrDefault(d => d.Id == id && d.NguoiDungId == userId);
            
            if (donHang == null)
            {
                return HttpNotFound();
            }
            return View(donHang);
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
