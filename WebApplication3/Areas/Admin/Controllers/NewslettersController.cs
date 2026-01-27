using System;
using System.Linq;
using System.Web.Mvc;
using WebApplication3.Models;
using PagedList;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class NewslettersController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/Newsletters
        public ActionResult Index(int? page)
        {
            var items = db.NewsletterSubscriptions.OrderByDescending(x => x.SubscribedDate);
            int pageSize = 20;
            int pageNumber = (page ?? 1);
            return View(items.ToPagedList(pageNumber, pageSize));
        }

        // POST: Admin/Newsletters/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var item = db.NewsletterSubscriptions.Find(id);
            if (item != null)
            {
                db.NewsletterSubscriptions.Remove(item);
                db.SaveChanges();
                TempData["Success"] = "Đã xóa email: " + item.Email;
            }
            return RedirectToAction("Index");
        }

        public void ExportToCsv()
        {
            var data = db.NewsletterSubscriptions.ToList();
            var sw = new System.IO.StreamWriter(Response.OutputStream, System.Text.Encoding.UTF8);
            
            // Add BOM for Excel to read UTF-8 correctly
            sw.Write('\uFEFF');
            
            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=Subscribers_" + DateTime.Now.ToString("yyyyMMdd") + ".csv");

            sw.WriteLine("Email,NgayDangKy,TrangThai");

            foreach (var item in data)
            {
                sw.WriteLine(string.Format("{0},{1},{2}", 
                    item.Email, 
                    item.SubscribedDate.ToString("yyyy-MM-dd HH:mm:ss"), 
                    item.IsActive ? "Active" : "Inactive"));
            }
            sw.Flush();
            Response.End();
        }

        // GET: Admin/Newsletters/StartCampaign
        public ActionResult StartCampaign()
        {
            ViewBag.SanPhams = new SelectList(db.SanPhams.Where(x => x.TrangThai).OrderByDescending(x => x.Id), "Id", "TenSanPham");
            return View();
        }

        // POST: Admin/Newsletters/SendCampaign
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendCampaign(int? SanPhamId, string Subject, string CustomMessage)
        {
            try
            {
                if (SanPhamId == null)
                {
                    TempData["Error"] = "Vui lòng chọn sản phẩm.";
                    return RedirectToAction("StartCampaign");
                }

                var product = db.SanPhams.Find(SanPhamId);
                if (product == null)
                {
                    TempData["Error"] = "Sản phẩm không tồn tại.";
                    return RedirectToAction("StartCampaign");
                }

                // Get Active Subscribers
                var subscribers = db.NewsletterSubscriptions.Where(x => x.IsActive).ToList();
                if (!subscribers.Any())
                {
                    TempData["Error"] = "Chưa có người đăng ký nhận tin.";
                    return RedirectToAction("StartCampaign");
                }

                int successCount = 0;
                string serverUrl = Request.Url.Scheme + "://" + Request.Url.Authority;

                foreach (var sub in subscribers)
                {
                    // Build Email Content
                    string body = $@"
                        <div style='font-family: Arial, sans-serif; color: #333;'>
                            <h2>Xin chào Quý khách,</h2>
                            <p>{(string.IsNullOrEmpty(CustomMessage) ? "Chúng tôi xin giới thiệu sản phẩm mới cực HOT vừa về hàng:" : CustomMessage)}</p>
                            <div style='border: 1px solid #ddd; padding: 15px; border-radius: 5px; text-align: center; max-width: 600px; margin: 20px auto;'>
                                <img src='{serverUrl}{product.AnhDaiDien}' style='max-width: 100%; height: auto; border-radius: 5px;' />
                                <h3 style='color: #d70018;'>{product.TenSanPham}</h3>
                                <p style='font-size: 18px; font-weight: bold;'>Giá: {string.Format("{0:N0}đ", product.GiaKhuyenMai ?? product.Gia)}</p>
                                <a href='{serverUrl}/Products/Details/{product.Id}' style='display: inline-block; padding: 10px 20px; background-color: #d70018; color: #fff; text-decoration: none; border-radius: 5px; font-weight: bold;'>XEM CHI TIẾT & MUA NGAY</a>
                            </div>
                            <p>Cảm ơn Quý khách đã đồng hành cùng chúng tôi.</p>
                            <hr />
                            <small>Nếu không muốn nhận email này, vui lòng <a href='#'>hủy đăng ký</a>.</small>
                        </div>";

                    if (SendEmail(sub.Email, Subject ?? $"Sản phẩm mới: {product.TenSanPham}", body))
                    {
                        successCount++;
                    }
                }

                TempData["Success"] = $"Đã gửi email thành công cho {successCount}/{subscribers.Count} người đăng ký.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi gửi email: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        private bool SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                var fromEmail = System.Configuration.ConfigurationManager.AppSettings["EmailUser"];
                var password = System.Configuration.ConfigurationManager.AppSettings["EmailPassword"];
                var host = System.Configuration.ConfigurationManager.AppSettings["EmailHost"];
                var port = int.Parse(System.Configuration.ConfigurationManager.AppSettings["EmailPort"]);

                using (var mail = new System.Net.Mail.MailMessage())
                {
                    mail.From = new System.Net.Mail.MailAddress(fromEmail, "MeiYuanYi");
                    mail.To.Add(toEmail);
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = true;

                    using (var smtp = new System.Net.Mail.SmtpClient(host, port))
                    {
                        smtp.Credentials = new System.Net.NetworkCredential(fromEmail, password);
                        smtp.EnableSsl = true; // Gmail requires SSL
                        smtp.Send(mail);
                    }
                }
                return true;
            }
            catch (Exception)
            {
                // Verify Logger or just return false
                return false;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
