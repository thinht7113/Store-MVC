using Microsoft.AspNet.Identity;
using System;
using System.Linq;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    [Authorize]
    public class YeuThichController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: YeuThich
        public ActionResult Index()
        {
            var userId = User.Identity.GetUserId();
            var list = db.YeuThichs.Where(x => x.NguoiDungId == userId).ToList();
            return View(list);
        }

        [HttpPost]
        public ActionResult Toggle(int sanPhamId)
        {
            var userId = User.Identity.GetUserId();
            var exists = db.YeuThichs.FirstOrDefault(x => x.NguoiDungId == userId && x.SanPhamId == sanPhamId);
            
            bool isAdded = false;
            if (exists != null)
            {
                db.YeuThichs.Remove(exists);
                isAdded = false;
            }
            else
            {
                var item = new YeuThich
                {
                    NguoiDungId = userId,
                    SanPhamId = sanPhamId,
                    NgayTao = DateTime.Now
                };
                db.YeuThichs.Add(item);
                isAdded = true;
            }
            db.SaveChanges();

            return Json(new { success = true, isAdded = isAdded });
        }
        
        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
