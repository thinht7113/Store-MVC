using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class BinhLuansController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            var bl = db.BinhLuans.Include(b => b.SanPham).Include(b => b.NguoiDung).OrderByDescending(b => b.NgayTao);
            return View(bl.ToList());
        }

        public ActionResult Approve(int id)
        {
            var bl = db.BinhLuans.Find(id);
            if (bl != null) { bl.DaDuyet = !bl.DaDuyet; db.SaveChanges(); }
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var bl = db.BinhLuans.Find(id);
            if (bl != null) { db.BinhLuans.Remove(bl); db.SaveChanges(); }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing) { if (disposing) db.Dispose(); base.Dispose(disposing); }
    }
}
