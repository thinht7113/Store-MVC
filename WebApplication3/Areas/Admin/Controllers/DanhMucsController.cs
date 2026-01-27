using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class DanhMucsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/DanhMucs
        public ActionResult Index()
        {
            var allCats = db.DanhMucs.OrderBy(d => d.ThuTu).ToList();
            var sortedCats = new System.Collections.Generic.List<DanhMuc>();
            
            // Recursive sort logic
            foreach (var cat in allCats.Where(c => c.DanhMucChaId == null))
            {
                sortedCats.Add(cat);
                AddChildren(allCats, sortedCats, cat.Id);
            }
            // Add any orphans (shouldn't happen usually but good for safety)
            foreach (var cat in allCats)
            {
                if (!sortedCats.Contains(cat)) sortedCats.Add(cat);
            }

            return View(sortedCats);
        }

        private void AddChildren(System.Collections.Generic.List<DanhMuc> all, System.Collections.Generic.List<DanhMuc> sorted, int parentId)
        {
            var children = all.Where(c => c.DanhMucChaId == parentId).OrderBy(c => c.ThuTu);
            foreach (var child in children)
            {
                sorted.Add(child);
                AddChildren(all, sorted, child.Id);
            }
        }

        // GET: Admin/DanhMucs/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DanhMuc danhMuc = db.DanhMucs.Find(id);
            if (danhMuc == null)
            {
                return HttpNotFound();
            }
            return View(danhMuc);
        }

        // GET: Admin/DanhMucs/Create
        public ActionResult Create()
        {
            ViewBag.DanhMucChaId = new SelectList(db.DanhMucs.Where(d => d.DanhMucChaId == null).OrderBy(d => d.ThuTu), "Id", "TenDanhMuc");
            return View();
        }

        // POST: Admin/DanhMucs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,TenDanhMuc,BiDanh,DanhMucChaId,ThuTu,TrangThai")] DanhMuc danhMuc)
        {
            if (ModelState.IsValid)
            {
                // Check duplicate
                if (db.DanhMucs.Any(x => x.TenDanhMuc == danhMuc.TenDanhMuc))
                {
                    ModelState.AddModelError("TenDanhMuc", "Tên danh mục này đã tồn tại. Vui lòng chọn tên khác.");
                    ViewBag.DanhMucChaId = new SelectList(db.DanhMucs.Where(d => d.DanhMucChaId == null).OrderBy(d => d.ThuTu), "Id", "TenDanhMuc", danhMuc.DanhMucChaId);
                    return View(danhMuc);
                }

                if (danhMuc.ThuTu == 0)
                {
                    var maxThuTu = db.DanhMucs.Max(d => (int?)d.ThuTu) ?? 0;
                    danhMuc.ThuTu = maxThuTu + 1;
                }
                danhMuc.NgayTao = DateTime.Now;
                db.DanhMucs.Add(danhMuc);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.DanhMucChaId = new SelectList(db.DanhMucs.Where(d => d.DanhMucChaId == null).OrderBy(d => d.ThuTu), "Id", "TenDanhMuc", danhMuc.DanhMucChaId);
            return View(danhMuc);
        }

        // GET: Admin/DanhMucs/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DanhMuc danhMuc = db.DanhMucs.Find(id);
            if (danhMuc == null)
            {
                return HttpNotFound();
            }
            // Exclude itself to prevent circular parent
            ViewBag.DanhMucChaId = new SelectList(db.DanhMucs.Where(d => d.Id != id && d.DanhMucChaId == null).OrderBy(d => d.ThuTu), "Id", "TenDanhMuc", danhMuc.DanhMucChaId);
            return View(danhMuc);
        }

        // POST: Admin/DanhMucs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,TenDanhMuc,BiDanh,DanhMucChaId,ThuTu,TrangThai,NgayTao")] DanhMuc danhMuc)
        {
            if (ModelState.IsValid)
            {
                // Check duplicate
                if (db.DanhMucs.Any(x => x.TenDanhMuc == danhMuc.TenDanhMuc && x.Id != danhMuc.Id))
                {
                    ModelState.AddModelError("TenDanhMuc", "Tên danh mục này đã tồn tại. Vui lòng chọn tên khác.");
                    ViewBag.DanhMucChaId = new SelectList(db.DanhMucs.Where(d => d.Id != danhMuc.Id && d.DanhMucChaId == null).OrderBy(d => d.ThuTu), "Id", "TenDanhMuc", danhMuc.DanhMucChaId);
                    return View(danhMuc);
                }

                db.Entry(danhMuc).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.DanhMucChaId = new SelectList(db.DanhMucs.Where(d => d.Id != danhMuc.Id && d.DanhMucChaId == null).OrderBy(d => d.ThuTu), "Id", "TenDanhMuc", danhMuc.DanhMucChaId);
            return View(danhMuc);
        }

        // GET: Admin/DanhMucs/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DanhMuc danhMuc = db.DanhMucs.Find(id);
            if (danhMuc == null)
            {
                return HttpNotFound();
            }
            
            if (danhMuc.DanhMucChaId != null)
            {
                var parent = db.DanhMucs.Find(danhMuc.DanhMucChaId);
                ViewBag.ParentName = parent != null ? parent.TenDanhMuc : "Không tìm thấy";
            }
            else
            {
                ViewBag.ParentName = "Danh Mục Gốc";
            }

            return View(danhMuc);
        }

        // POST: Admin/DanhMucs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            DanhMuc danhMuc = db.DanhMucs.Find(id);
            db.DanhMucs.Remove(danhMuc);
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
