using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class TinTucController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: TinTuc
        public ActionResult Index()
        {
            // Get active news, latest first
            var news = db.TinTucs.Where(t => t.HienThi).OrderByDescending(t => t.NgayTao).ToList();
            return View(news);
        }

        // GET: TinTuc/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TinTuc tinTuc = db.TinTucs.Find(id);
            if (tinTuc == null || !tinTuc.HienThi)
            {
                return HttpNotFound();
            }
            return View(tinTuc);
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
