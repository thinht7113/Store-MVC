using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;
using System.Data.Entity;

namespace WebApplication3.Controllers
{
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index(int? selectedSlotId)
        {
            ViewBag.CurrentSort = "today_suggest";

            // 1. Get Featured Products
            var featuredProducts = db.SanPhams
                .Where(p => p.TrangThai && p.NoiBat)
                .OrderByDescending(p => p.NgayTao)
                .Take(8)
                .ToList();

            // 2. Flash Sale Logic (Multiple Slots)
            var now = DateTime.Now;
            
            // Get Active & Upcoming Slots (Limit 5)
            var slots = db.FlashSaleSlots
                .Include(s => s.SanPhams)
                .Where(s => s.IsActive && s.EndTime >= now)
                .OrderBy(s => s.StartTime)
                .Take(5)
                .ToList();

            FlashSaleSlot activeSlot = null;
            
            // Try to find requested slot
            if (selectedSlotId.HasValue)
            {
                activeSlot = slots.FirstOrDefault(s => s.Id == selectedSlotId.Value);
            }

            // Default: Find currently running slot, or first upcoming
            if (activeSlot == null)
            {
                activeSlot = slots.FirstOrDefault(s => s.StartTime <= now && s.EndTime >= now)
                             ?? slots.FirstOrDefault();
            }

            ViewBag.FlashSaleSlots = slots;
            ViewBag.ActiveSlot = activeSlot;
            ViewBag.FlashSaleEndTime = activeSlot?.EndTime;
            
            // Get Products for the SELECTED slot
            if (activeSlot != null)
            {
                 // Re-query to filter products if needed, or use loaded
                 // Ensure we show products specifically for this slot
                 // Note: The Include above loads all products for the slot. 
                 // If you have "Status" for FlashSaleProduct, filter here.
                 ViewBag.FlashSaleProducts = activeSlot.SanPhams
                     .Where(p => p.TrangThai)
                     .Take(15)
                     .ToList();
            }
            else
            {
                ViewBag.FlashSaleProducts = new List<SanPham>();
            }

            ViewBag.FeaturedProducts = featuredProducts;
            ViewBag.NewProducts = GetFilteredProducts("today_suggest");
            ViewBag.Banners = db.QuangCaos.Where(x => x.HienThi).OrderBy(x => x.ThuTu).ToList();
            
            ViewBag.Categories = db.DanhMucs.Where(d => d.TrangThai).OrderBy(d => d.ThuTu).ToList();
            ViewBag.LatestNews = db.TinTucs.Where(t => t.HienThi).OrderByDescending(t => t.NgayTao).Take(3).ToList();

            return View();
        }

        public ActionResult GetFlashSaleSlotProducts(int slotId)
        {
            var slot = db.FlashSaleSlots.Include(s => s.SanPhams).FirstOrDefault(s => s.Id == slotId);
            if (slot != null && slot.SanPhams != null)
            {
                var products = slot.SanPhams.Where(p => p.TrangThai).Take(15).ToList();
                return PartialView("_FlashSaleCarouselItems", products);
            }
            return Content("");
        }

        [ChildActionOnly]
        public ActionResult MegaMenu()
        {
            var categories = db.DanhMucs.Where(d => d.TrangThai).OrderBy(d => d.ThuTu).ToList();
            return PartialView("_MegaMenu", categories);
        }

        public ActionResult GetProductGrid(string sort)
        {
            var products = GetFilteredProducts(sort);
            return PartialView("_ProductGrid", products);
        }

        private List<SanPham> GetFilteredProducts(string sort)
        {
            List<SanPham> gridProducts;
            if (sort == "best_selling")
            {
                gridProducts = db.SanPhams.Where(p => p.TrangThai && p.BanChay).OrderByDescending(p => p.NgayTao).Take(15).ToList();
            }
            else if (sort == "newest")
            {
                gridProducts = db.SanPhams.Where(p => p.TrangThai && p.Moi).OrderByDescending(p => p.NgayTao).Take(15).ToList();
            }
            else // today_suggest
            {
                // Simple suggestion: mix of Promo and High View items (or random)
                gridProducts = db.SanPhams
                    .Where(p => p.TrangThai)
                    .OrderBy(x => Guid.NewGuid()) // Random shuffle
                    .Take(15)
                    .ToList();
            }
            return gridProducts;
        }

        public ActionResult GioiThieu()
        {
            return View();
        }

        public ActionResult LienHe()
        {
            return View();
        }

        public ActionResult ChinhSach()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult FreeShip()
        {
            return View();
        }

        public ActionResult HoanXu()
        {
            return View();
        }

        public ActionResult GiaoNhanh()
        {
            return View();
        }

        public ActionResult ChinhHang()
        {
            return View();
        }

        public ActionResult NapThe()
        {
            return View();
        }
        public ActionResult Privacy()
        {
            return View();
        }

        public ActionResult Terms()
        {
            return View();
        }

        public ActionResult ReturnPolicy()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Subscribe(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return Json(new { success = false, message = "Email không được để trống" });
            }
            
            if (db.NewsletterSubscriptions.Any(n => n.Email == email))
            {
                return Json(new { success = false, message = "Email này đã đăng ký rồi!" });
            }

            var sub = new NewsletterSubscription
            {
                Email = email,
                SubscribedDate = DateTime.Now,
                IsActive = true
            };
            db.NewsletterSubscriptions.Add(sub);
            db.SaveChanges();

            return Json(new { success = true, message = "Đăng ký nhận tin thành công!" });
        }

        [HttpPost]
        public ActionResult SendContact(string hoTen, string email, string tieuDe, string noiDung)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(noiDung))
            {
                 return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin!" });
            }

            // TODO: Implement real DB saving when table is ready
            // Removing fake delay
            return Json(new { success = true, message = "Cảm ơn bạn đã liên hệ. Chúng tôi sẽ phản hồi sớm nhất!" });
        }


    }
}
