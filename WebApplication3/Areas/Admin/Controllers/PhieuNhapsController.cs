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
    public class PhieuNhapsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/PhieuNhaps
        public ActionResult Index()
        {
            var phieuNhaps = db.PhieuNhaps.Include(p => p.NhaCungCap).OrderByDescending(p => p.NgayNhap);
            return View(phieuNhaps.ToList());
        }

        // GET: Admin/PhieuNhaps/Create
        public ActionResult Create()
        {
            ViewBag.NhaCungCapId = new SelectList(db.NhaCungCaps, "Id", "TenNhaCungCap");
            ViewBag.SanPhams = db.SanPhams.Select(s => new { s.Id, s.TenSanPham, s.GiaGoc }).ToList();
            return View();
        }

        // POST: Admin/PhieuNhaps/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,NhaCungCapId,GhiChu")] PhieuNhap phieuNhap, List<ChiTietPhieuNhap> ChiTietPhieuNhaps)
        {
            if (ModelState.IsValid && ChiTietPhieuNhaps != null && ChiTietPhieuNhaps.Count > 0)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // 1. Save Master
                        phieuNhap.NgayNhap = DateTime.Now;
                        phieuNhap.NguoiLap = User.Identity.Name;
                        phieuNhap.TongTien = ChiTietPhieuNhaps.Sum(x => x.ThanhTien);
                        
                        db.PhieuNhaps.Add(phieuNhap);
                        db.SaveChanges(); // Get Id

                        // 2. Save Details & Update Inventory
                        foreach (var item in ChiTietPhieuNhaps)
                        {
                            item.PhieuNhapId = phieuNhap.Id;
                            
                            // Get Product to update Inventory
                            var sanPham = db.SanPhams.Find(item.SanPhamId);
                            if (sanPham != null)
                            {
                                // Calculate Weighted Average Cost
                                // NewPrice = ((OldQty * OldPrice) + (NewQty * NewPrice)) / (OldQty + NewQty)
                                decimal oldTotal = (decimal)(sanPham.SoLuong * (sanPham.GiaGoc ?? 0));
                                decimal newTotal = oldTotal + item.ThanhTien;
                                int newQty = sanPham.SoLuong + item.SoLuong;

                                if (newQty > 0)
                                {
                                    sanPham.GiaGoc = Math.Round(newTotal / newQty, 0);
                                }
                                
                                sanPham.SoLuong = newQty;
                                db.Entry(sanPham).State = EntityState.Modified;
                            }

                            db.ChiTietPhieuNhaps.Add(item);
                        }
                        
                        db.SaveChanges();
                        transaction.Commit();
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "Lỗi xử lý phiếu nhập: " + ex.Message);
                    }
                }
            }
            if (ChiTietPhieuNhaps == null || ChiTietPhieuNhaps.Count == 0)
            {
                 ModelState.AddModelError("", "Vui lòng thêm ít nhất 1 sản phẩm.");
            }

            ViewBag.NhaCungCapId = new SelectList(db.NhaCungCaps, "Id", "TenNhaCungCap", phieuNhap.NhaCungCapId);
            ViewBag.SanPhams = db.SanPhams.Select(s => new { s.Id, s.TenSanPham, s.GiaGoc }).ToList();
            return View(phieuNhap);
        }

        // GET: Admin/PhieuNhaps/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            PhieuNhap phieuNhap = db.PhieuNhaps.Include(p => p.ChiTietPhieuNhaps.Select(c => c.SanPham)).Include(p => p.NhaCungCap).FirstOrDefault(p => p.Id == id);
            if (phieuNhap == null) return HttpNotFound();
            return View(phieuNhap);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
