using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CauHinhController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            // Always redirect to edit the first record, or create if not exists
            var config = db.CauHinhs.FirstOrDefault();
            if (config == null)
            {
                config = new CauHinh { TenWebsite = "My Website" };
                db.CauHinhs.Add(config);
                db.SaveChanges();
            }
            return RedirectToAction("Edit", new { id = config.Id });
        }

        public ActionResult Edit(int id)
        {
            var config = db.CauHinhs.Find(id);
            if (config == null) return HttpNotFound();
            return View(config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CauHinh cauHinh, System.Web.HttpPostedFileBase qrImage)
        {
            if (ModelState.IsValid)
            {
                // Handle Image Upload
                if (qrImage != null && qrImage.ContentLength > 0)
                {
                    string fileName = System.IO.Path.GetFileName(qrImage.FileName);
                    string path = System.IO.Path.Combine(Server.MapPath("~/Uploads/Config/"), fileName);
                    
                    // Create directory if not exists
                    string dir = Server.MapPath("~/Uploads/Config/");
                    if (!System.IO.Directory.Exists(dir))
                    {
                        System.IO.Directory.CreateDirectory(dir);
                    }

                    qrImage.SaveAs(path);
                    cauHinh.AnhQrCode = "/Uploads/Config/" + fileName;
                }
                else
                {
                    // Keep old image if not uploading new one
                    var oldConfig = db.CauHinhs.AsNoTracking().FirstOrDefault(c => c.Id == cauHinh.Id);
                    if (oldConfig != null)
                    {
                        cauHinh.AnhQrCode = oldConfig.AnhQrCode;
                    }
                }

                db.Entry(cauHinh).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Cập nhật cấu hình thành công!";
                return View(cauHinh);
            }
            return View(cauHinh);
        }

        protected override void Dispose(bool disposing) { if (disposing) db.Dispose(); base.Dispose(disposing); }
    }
}
