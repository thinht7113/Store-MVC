using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class StatsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/Stats/GetRevenueData
        public ActionResult GetRevenueData(int days = 7)
        {
            var startDate = DateTime.Today.AddDays(-days);
            
            // Group by Date
            var data = db.DonHangs
                .Where(x => x.NgayDat >= startDate && x.TrangThai == 4) // Only Completed Orders
                .GroupBy(x => DbFunctions.TruncateTime(x.NgayDat))
                .Select(g => new {
                    Date = g.Key,
                    Revenue = g.Sum(x => (decimal?)x.TongTien) ?? 0
                })
                .ToList()
                .Select(x => new {
                    Date = x.Date.Value.ToString("dd/MM"),
                    Revenue = x.Revenue
                })
                .ToList();

            // Fill missing days with 0
            var result = new List<object>();
            for (int i = 0; i <= days; i++)
            {
                var dt = startDate.AddDays(i);
                var dtStr = dt.ToString("dd/MM");
                var existing = data.FirstOrDefault(x => x.Date == dtStr);
                result.Add(new {
                    Date = dtStr,
                    Revenue = existing != null ? existing.Revenue : 0
                });
            }

            // Format for Chart.js
            var labels = new List<string>();
            var values = new List<decimal>();
            
            foreach(dynamic item in result)
            {
                labels.Add(item.Date);
                values.Add(item.Revenue);
            }

            return Json(new { labels = labels, values = values }, JsonRequestBehavior.AllowGet);
        }

        // GET: Admin/Stats/GetCategoryData
        public ActionResult GetCategoryData()
        {
            var data = db.SanPhams
                .GroupBy(p => p.DanhMuc.TenDanhMuc)
                .Select(g => new {
                    Label = g.Key,
                    Count = g.Count()
                })
                .ToList();
            
            return Json(new { 
                labels = data.Select(x => x.Label), 
                values = data.Select(x => x.Count) 
            }, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
