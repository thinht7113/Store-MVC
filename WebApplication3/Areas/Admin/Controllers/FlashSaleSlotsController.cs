using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class FlashSaleSlotsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/FlashSaleSlots
        public ActionResult Index()
        {
            return View(db.FlashSaleSlots.ToList());
        }

        // GET: Admin/FlashSaleSlots/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/FlashSaleSlots/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,StartTime,EndTime,Description,IsActive")] FlashSaleSlot slot)
        {
            if (ModelState.IsValid)
            {
                db.FlashSaleSlots.Add(slot);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(slot);
        }

        // GET: Admin/FlashSaleSlots/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var slot = db.FlashSaleSlots.Include(s => s.SanPhams).FirstOrDefault(s => s.Id == id);
            if (slot == null) return HttpNotFound();
            return View(slot);
        }

        // GET: Admin/FlashSaleSlots/AddProducts/5
        public ActionResult AddProducts(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var slot = db.FlashSaleSlots.Find(id);
            if (slot == null) return HttpNotFound();

            ViewBag.SlotId = id;
            ViewBag.SlotTime = $"{slot.StartTime:HH:mm} - {slot.EndTime:HH:mm}";
            
            // Get products NOT yet in any slot (or explicitly allow re-assign)
            var products = db.SanPhams.Where(p => p.TrangThai).ToList();
            return View(products);
        }

        // POST: Admin/FlashSaleSlots/AddProducts
        [HttpPost]
        public ActionResult AddProducts(int slotId, int[] productIds)
        {
            var slot = db.FlashSaleSlots.Find(slotId);
            if (slot == null) return HttpNotFound();

            if (productIds != null)
            {
                foreach (var pid in productIds)
                {
                    var p = db.SanPhams.Find(pid);
                    if (p != null)
                    {
                        p.FlashSaleSlotId = slotId;
                        p.IsFlashSale = true;
                        p.GiaFlashSale = p.Gia * 0.8m; // Default 20% off
                        p.NgayKetThucFlashSale = slot.EndTime;
                    }
                }
                db.SaveChanges();
            }
            return RedirectToAction("Details", new { id = slotId });
        }

        // GET: Admin/FlashSaleSlots/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index"); // Prevent 400 error
            var slot = db.FlashSaleSlots.Find(id);
            if (slot == null) return HttpNotFound();
            return View(slot);
        }

        // POST: Admin/FlashSaleSlots/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,StartTime,EndTime,Description,IsActive")] FlashSaleSlot slot)
        {
            if (ModelState.IsValid)
            {
                db.Entry(slot).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(slot);
        }

        // GET: Admin/FlashSaleSlots/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction("Index"); // Prevent 400 error
            var slot = db.FlashSaleSlots.Find(id);
            if (slot == null) return HttpNotFound();
            return View(slot);
        }

        // POST: Admin/FlashSaleSlots/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var slot = db.FlashSaleSlots.Include(s => s.SanPhams).FirstOrDefault(s => s.Id == id);
            
            // Clear FlashSale data from products
            if(slot.SanPhams != null) {
                foreach(var p in slot.SanPhams) {
                    p.FlashSaleSlotId = null;
                    p.IsFlashSale = false;
                }
            }
            
            db.FlashSaleSlots.Remove(slot);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
