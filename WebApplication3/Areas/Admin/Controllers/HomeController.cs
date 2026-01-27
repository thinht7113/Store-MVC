using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/Home
        public ActionResult Index()
        {
            // Calculate Dashboard Stats
            
            // 1. Total Revenue (Success Orders)
            var totalRevenue = db.DonHangs
                .Where(x => x.TrangThai == 4) // Assuming 4 is 'Success'
                .Sum(x => (decimal?)x.TongTien) ?? 0;

            // 2. Count Orders (New)
            var newOrdersCount = db.DonHangs.Count(x => x.TrangThai == 1); // 1 is 'Pending'

            // 3. Count Product
            var productsCount = db.SanPhams.Count();

            // 4. Count Users
            var usersCount = db.Users.Count();

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.NewOrdersCount = newOrdersCount;
            ViewBag.ProductsCount = productsCount;
            ViewBag.UsersCount = usersCount;

            // 5. Most Viewed Products (New)
            ViewBag.MostViewedProducts = db.SanPhams
                .OrderByDescending(p => p.LuotXem)
                .Take(5)
                .Select(p => new { p.TenSanPham, p.LuotXem, p.Gia })
                .ToList()
                .Select(x => new SanPham { TenSanPham = x.TenSanPham, LuotXem = x.LuotXem, Gia = x.Gia }) // Map back for easier view usage
                .ToList();

            // 6. Best Selling Products (New - Calculated from Order Details)
            ViewBag.BestSellingProducts = db.ChiTietDonHangs
                .GroupBy(d => d.SanPhamId)
                .Select(g => new 
                { 
                    ProductId = g.Key, 
                    TotalSold = g.Sum(x => x.SoLuong) 
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(5)
                .Join(db.SanPhams, 
                    stat => stat.ProductId, 
                    prod => prod.Id, 
                    (stat, prod) => new { Product = prod, Sold = stat.TotalSold })
                .ToList()
                .Select(x => { x.Product.SoLuongDaBan = x.Sold; return x.Product; }) // Assuming SoLuongDaBan is a transient field or reusing a field for display
                .ToList();

            // Recent Orders
            var recentOrders = db.DonHangs.OrderByDescending(x => x.NgayDat).Take(5).ToList();

            return View(recentOrders);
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
