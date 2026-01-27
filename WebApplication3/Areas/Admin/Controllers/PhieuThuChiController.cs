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
    public class PhieuThuChiController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/PhieuThuChi
        public ActionResult Index(DateTime? fromDate, DateTime? toDate)
        {
            var query = db.PhieuThuChis.AsQueryable();

            if (fromDate.HasValue)
            {
                query = query.Where(x => x.NgayTao >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.AddDays(1);
                query = query.Where(x => x.NgayTao < endDate);
            }

            query = query.OrderByDescending(x => x.NgayTao);

            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            return View(query.ToList());
        }

        // GET: Admin/PhieuThuChi/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PhieuThuChi phieuThuChi = db.PhieuThuChis.Find(id);
            if (phieuThuChi == null)
            {
                return HttpNotFound();
            }
            return View(phieuThuChi);
        }

        // GET: Admin/PhieuThuChi/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/PhieuThuChi/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,LaPhieuThu,SoTien,LyDo,GhiChu")] PhieuThuChi phieuThuChi)
        {
            if (ModelState.IsValid)
            {
                phieuThuChi.NgayTao = DateTime.Now;
                phieuThuChi.NguoiTao = User.Identity.Name;

                db.PhieuThuChis.Add(phieuThuChi);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(phieuThuChi);
        }

        // GET: Admin/PhieuThuChi/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PhieuThuChi phieuThuChi = db.PhieuThuChis.Find(id);
            if (phieuThuChi == null)
            {
                return HttpNotFound();
            }
            return View(phieuThuChi);
        }

        // POST: Admin/PhieuThuChi/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,LaPhieuThu,SoTien,LyDo,GhiChu,NgayTao,NguoiTao")] PhieuThuChi phieuThuChi)
        {
            if (ModelState.IsValid)
            {
                db.Entry(phieuThuChi).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(phieuThuChi);
        }

        // GET: Admin/PhieuThuChi/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PhieuThuChi phieuThuChi = db.PhieuThuChis.Find(id);
            if (phieuThuChi == null)
            {
                return HttpNotFound();
            }
            return View(phieuThuChi);
        }

        // POST: Admin/PhieuThuChi/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            PhieuThuChi phieuThuChi = db.PhieuThuChis.Find(id);
            db.PhieuThuChis.Remove(phieuThuChi);
            db.SaveChanges();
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
