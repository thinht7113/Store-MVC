using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class SanPhamsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/SanPhams
        public ActionResult Index()
        {
            var sanPhams = db.SanPhams.Include(s => s.DanhMuc);
            return View(sanPhams.ToList());
        }

        // GET: Admin/SanPhams/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SanPham sanPham = db.SanPhams.Find(id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }
            return View(sanPham);
        }

        // GET: Admin/SanPhams/Create
        public ActionResult Create()
        {
            ViewBag.DanhMucId = new SelectList(db.DanhMucs, "Id", "TenDanhMuc");
            return View();
        }

        // POST: Admin/SanPhams/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,TenSanPham,BiDanh,DanhMucId,Gia,GiaKhuyenMai,SoLuong,MoTaNgan,MoTaChiTiet,TrangThai,NoiBat,Moi,BanChay,IsFlashSale,GiaFlashSale,NgayKetThucFlashSale,AnhDaiDien,GiaGoc")] SanPham sanPham, HttpPostedFileBase HinhAnh)
        {
            if (ModelState.IsValid)
            {
                // Check duplicate
                if (db.SanPhams.Any(x => x.TenSanPham == sanPham.TenSanPham))
                {
                    ModelState.AddModelError("TenSanPham", "Tên sản phẩm này đã tồn tại. Vui lòng chọn tên khác.");
                    ViewBag.DanhMucId = new SelectList(db.DanhMucs, "Id", "TenDanhMuc", sanPham.DanhMucId);
                    return View(sanPham);
                }

                if (HinhAnh != null && HinhAnh.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(HinhAnh.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/Uploads/"), fileName);
                    
                    // Ensure directory exists
                    var directory = Server.MapPath("~/Content/Uploads/");
                    if (!Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    HinhAnh.SaveAs(path);
                    sanPham.AnhDaiDien = "/Content/Uploads/" + fileName;
                }

                sanPham.NgayTao = DateTime.Now;
                


                try
                {
                    db.SanPhams.Add(sanPham);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                     ModelState.AddModelError("", "Đã xảy ra lỗi khi lưu sản phẩm: " + ex.Message);
                }
                return View(sanPham);
            }

            ViewBag.DanhMucId = new SelectList(db.DanhMucs, "Id", "TenDanhMuc", sanPham.DanhMucId);
            return View(sanPham);
        }

        // GET: Admin/SanPhams/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SanPham sanPham = db.SanPhams.Find(id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }
            ViewBag.DanhMucId = new SelectList(db.DanhMucs, "Id", "TenDanhMuc", sanPham.DanhMucId);
            return View(sanPham);
        }

        // POST: Admin/SanPhams/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,TenSanPham,BiDanh,DanhMucId,Gia,GiaKhuyenMai,SoLuong,MoTaNgan,MoTaChiTiet,AnhDaiDien,TrangThai,NoiBat,Moi,BanChay,NgayTao,IsFlashSale,GiaFlashSale,NgayKetThucFlashSale,GiaGoc")] SanPham sanPham, HttpPostedFileBase HinhAnhUpload)
        {
            if (ModelState.IsValid)
            {
                // Check duplicate
                if (db.SanPhams.Any(x => x.TenSanPham == sanPham.TenSanPham && x.Id != sanPham.Id))
                {
                    ModelState.AddModelError("TenSanPham", "Tên sản phẩm này đã tồn tại. Vui lòng chọn tên khác.");
                     ViewBag.DanhMucId = new SelectList(db.DanhMucs, "Id", "TenDanhMuc", sanPham.DanhMucId);
                    return View(sanPham);
                }

                if (HinhAnhUpload != null && HinhAnhUpload.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(HinhAnhUpload.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/Uploads/"), fileName);
                    
                    // Ensure directory exists
                    var directory = Server.MapPath("~/Content/Uploads/");
                    if (!Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    HinhAnhUpload.SaveAs(path);
                    sanPham.AnhDaiDien = "/Content/Uploads/" + fileName;
                }



                try
                {
                    db.Entry(sanPham).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Đã xảy ra lỗi khi cập nhật sản phẩm: " + ex.Message);
                }
                return View(sanPham);
            }
            ViewBag.DanhMucId = new SelectList(db.DanhMucs, "Id", "TenDanhMuc", sanPham.DanhMucId);
            return View(sanPham);
        }

        // GET: Admin/SanPhams/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SanPham sanPham = db.SanPhams.Find(id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }
            return View(sanPham);
        }

        // POST: Admin/SanPhams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SanPham sanPham = db.SanPhams.Find(id);
            db.SanPhams.Remove(sanPham);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // POST: Admin/SanPhams/DeleteMultiple
        [HttpPost]
        public ActionResult DeleteMultiple(List<int> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return Json(new { success = false, message = "Không có mục nào được chọn." });
            }

            try
            {
                var itemsToDelete = db.SanPhams.Where(x => ids.Contains(x.Id)).ToList();
                db.SanPhams.RemoveRange(itemsToDelete);
                db.SaveChanges();
                TempData["Message"] = $"Đã xóa {itemsToDelete.Count} sản phẩm thành công.";
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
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
