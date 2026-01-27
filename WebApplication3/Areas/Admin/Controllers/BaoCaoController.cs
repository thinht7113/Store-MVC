using System;
using System.Linq;
using System.Web.Mvc;
using WebApplication3.Models;
using System.Data.Entity;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BaoCaoController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/BaoCao
        public ActionResult Index()
        {
            // Top Selling Products
            var topProducts = db.ChiTietDonHangs
                .GroupBy(x => x.SanPham)
                .Select(g => new TopProductViewModel
                {
                    TenSanPham = g.Key.TenSanPham,
                    SoLuongBan = g.Sum(x => x.SoLuong),
                    DoanhThu = g.Sum(x => x.DonGia * x.SoLuong)
                })
                .OrderByDescending(x => x.DoanhThu)
                .Take(5)
                .ToList();

            ViewBag.TopProducts = topProducts;

            // Revenue Today
            var today = DateTime.Today;
            ViewBag.RevenueToday = db.DonHangs
                .Where(x => x.NgayDat >= today && x.TrangThai == 4)
                .ToList() // Execute in memory if Sum fails on null
                .Sum(x => x.TongTien);

            return View();
        }

        public ActionResult Inventory()
        {
            // Low Stock
            var lowStock = db.SanPhams.Where(x => x.SoLuong < 10).ToList();
            
            // Total Inventory Value (Cost vs Retail)
            var totalCostValue = db.SanPhams.Sum(x => (decimal?)(x.SoLuong * x.GiaGoc)) ?? 0;
            var totalRetailValue = db.SanPhams.Sum(x => (decimal?)(x.SoLuong * x.Gia));

            ViewBag.TotalCostValue = totalCostValue;
            ViewBag.TotalRetailValue = totalRetailValue ?? 0;

            return View(lowStock);
        }
        public ActionResult Financial(DateTime? fromDate, DateTime? toDate)
        {
            var startDate = fromDate ?? DateTime.Today.AddDays(-30);
            var endDate = toDate ?? DateTime.Today;
            var endDateInclusive = endDate.AddDays(1);

            // 1. Sales Revenue (Completed Orders)
            var salesRevenue = db.DonHangs
                .Where(x => x.TrangThai == 4 && x.NgayDat >= startDate && x.NgayDat < endDateInclusive)
                .ToList() // Force execution for Sum
                .Sum(x => x.TongTien);

            // 2. Extra Income (Phieu Thu)
            var otherIncome = db.PhieuThuChis
                .Where(x => x.LaPhieuThu && x.NgayTao >= startDate && x.NgayTao < endDateInclusive)
                .ToList()
                .Sum(x => x.SoTien);

            // 3. Expenses (Phieu Chi)
            var expenses = db.PhieuThuChis
                .Where(x => !x.LaPhieuThu && x.NgayTao >= startDate && x.NgayTao < endDateInclusive)
                .ToList()
                .Sum(x => x.SoTien);

            // 4. Import Cost (Phieu Nhap - Optional, if you want "COGS")
            // Assuming we just track Cash Flow for now as requested. 
            // If user wants COGS, we'd need Sum(PhieuNhap.TongTien)
            
            var netProfit = (salesRevenue + otherIncome) - expenses;

            ViewBag.FromDate = startDate.ToString("yyyy-MM-dd");
            ViewBag.ToDate = endDate.ToString("yyyy-MM-dd");

            ViewBag.SalesRevenue = salesRevenue;
            ViewBag.OtherIncome = otherIncome;
            ViewBag.Expenses = expenses;
            ViewBag.NetProfit = netProfit;

            // Chart Data (Last 7 days simplified, or pass range)
            
            return View();
        }
    }

    public class TopProductViewModel
    {
        public string TenSanPham { get; set; }
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }
}
