using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class NguoiDungController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private UserManager<ApplicationUser> userManager;

        public NguoiDungController()
        {
            userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));
        }

        // GET: Admin/NguoiDung
        public ActionResult Index()
        {
            var users = db.Users.ToList();
            // Optional: ViewModel to hold Role Names for display efficiency
            return View(users);
        }

        // GET: Admin/NguoiDung/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var user = db.Users.Find(id);
            if (user == null) return HttpNotFound();

            ViewBag.Roles = new SelectList(db.Roles.ToList(), "Name", "Name");
            return View(user);
        }

        // POST: Admin/NguoiDung/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(string id, string RoleName, bool LockoutEnabled)
        {
            var user = userManager.FindById(id);
            if (user != null)
            {
                // Update Lock Status
                user.LockoutEnabled = true; // Ensure mechanism is on
                if (LockoutEnabled)
                {
                    user.LockoutEndDateUtc = DateTime.UtcNow.AddYears(100); // Lock forever
                }
                else
                {
                    user.LockoutEndDateUtc = null; // Unlock
                }
                
                // Update Roles
                var oldRoles = userManager.GetRoles(user.Id);
                if (oldRoles.Count > 0)
                {
                    userManager.RemoveFromRoles(user.Id, oldRoles.ToArray());
                }
                if (!string.IsNullOrEmpty(RoleName))
                {
                    userManager.AddToRole(user.Id, RoleName);
                }

                userManager.Update(user);
                return RedirectToAction("Index");
            }
            return View(user);
        }

        public ActionResult Delete(string id)
        {
            var user = userManager.FindById(id);
            if (user != null)
            {
                userManager.Delete(user);
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
                userManager.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
