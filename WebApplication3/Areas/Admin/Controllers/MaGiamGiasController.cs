using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MaGiamGiasController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View(db.MaGiamGias.OrderByDescending(x => x.Id).ToList());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MaGiamGia item)
        {
            if (ModelState.IsValid)
            {
                // Check duplicate code
                if (db.MaGiamGias.Any(x => x.MaCode == item.MaCode))
                {
                    ModelState.AddModelError("MaCode", "Mã giảm giá này đã tồn tại.");
                    return View(item);
                }

                db.MaGiamGias.Add(item);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(item);
        }

        public ActionResult Edit(int id)
        {
            var item = db.MaGiamGias.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MaGiamGia item)
        {
            if (ModelState.IsValid)
            {
                 // Check duplicate code (excluding current id)
                if (db.MaGiamGias.Any(x => x.MaCode == item.MaCode && x.Id != item.Id))
                {
                    ModelState.AddModelError("MaCode", "Mã giảm giá này đã tồn tại.");
                    return View(item);
                }

                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(item);
        }

        public ActionResult Delete(int id)
        {
            var item = db.MaGiamGias.Find(id);
            if (item != null) { db.MaGiamGias.Remove(item); db.SaveChanges(); }
            return RedirectToAction("Index");
        }
        
        protected override void Dispose(bool disposing) { if (disposing) db.Dispose(); base.Dispose(disposing); }
    }
}
