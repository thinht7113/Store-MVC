using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class BanHangController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/BanHang
        public ActionResult Index(string search)
        {
            var products = db.SanPhams.Where(x => x.TrangThai && x.SoLuong > 0);
            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(x => x.TenSanPham.Contains(search));
                // Wait, SanPham.cs had: Id, TenSanPham, BiDanh, DanhMucId, Gia...
                // It does NOT have MaSanPham. It has MaCode in MaGiamGia but not SanPham.
                // Re-read SanPham.cs carefully.
                // Line 18: TenSanPham
                // Line 22: BiDanh
                // No MaSanPham. It has Id.
                // I should search by Id or just name? 
                // "products = products.Where(x => x.TenSanPham.Contains(search));"
            }
            return View(products.OrderByDescending(x => x.Id).ToList());
        }

        // Add to POS Cart (Session)
        [HttpPost]
        public ActionResult AddToCart(int id)
        {
            var product = db.SanPhams.Find(id);
            if (product != null)
            {
                var cart = Session["PosCart"] as List<CartItem> ?? new List<CartItem>();
                var item = cart.FirstOrDefault(x => x.SanPhamId == id);
                if (item != null)
                {
                    item.SoLuong++;
                    // item.ThanhTien auto updates
                }
                else
                {
                    cart.Add(new CartItem
                    {
                        SanPhamId = product.Id,
                        TenSanPham = product.TenSanPham,
                        AnhDaiDien = product.AnhDaiDien,
                        Gia = product.Gia,
                        SoLuong = 1
                    });
                }
                Session["PosCart"] = cart;
            }
            return RedirectToAction("Index");
        }

        // Update Quantity
        [HttpPost]
        public ActionResult UpdateCart(int id, int quantity)
        {
            var cart = Session["PosCart"] as List<CartItem>;
            if (cart != null)
            {
                var item = cart.FirstOrDefault(x => x.SanPhamId == id);
                if (item != null)
                {
                    if (quantity <= 0) cart.Remove(item);
                    else
                    {
                        item.SoLuong = quantity;
                    }
                }
                Session["PosCart"] = cart;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Checkout(string customerName, string customerPhone)
        {
            var cart = Session["PosCart"] as List<CartItem>;
            if (cart == null || !cart.Any()) return RedirectToAction("Index");

            try
            {
                var order = new DonHang
                {
                    NgayDat = DateTime.Now,
                    TrangThai = 4, // Completed immediately for POS
                    DiaChiGiaoHang = "Mua tại quầy",
                    SoDienThoai = customerPhone ?? "0000000000",
                    TongTien = cart.Sum(x => x.ThanhTien),
                    GhiChu = "Đơn hàng POS - Khách: " + customerName
                };

                // Link to user if phone exists? Skip for now, simpler POS
                // Ideally create a "Walk-in" user or similar

                db.DonHangs.Add(order);
                db.SaveChanges(); // Get ID

                foreach (var item in cart)
                {
                    var detail = new ChiTietDonHang
                    {
                        DonHangId = order.Id,
                        SanPhamId = item.SanPhamId,
                        SoLuong = item.SoLuong,
                        DonGia = item.Gia
                    };
                    db.ChiTietDonHangs.Add(detail);

                    // Deduct stock
                    var p = db.SanPhams.Find(item.SanPhamId);
                    if (p != null) p.SoLuong -= item.SoLuong;
                }

                db.SaveChanges();
                Session["PosCart"] = null; // Clear
                TempData["Success"] = "Thanh toán thành công đơn hàng #" + order.Id;
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi thanh toán: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult ClearCart()
        {
            Session["PosCart"] = null;
            return RedirectToAction("Index");
        }
        // --- API FOR SPA POS ---

        [HttpGet]
        // API: Get Products for SPA POS (Updated Logic)
        public JsonResult GetProducts(string keyword)
        {
            try
            {
                var query = db.SanPhams.Where(x => x.TrangThai);
                
                if (!string.IsNullOrEmpty(keyword))
                {
                    keyword = keyword.ToLower();
                    query = query.Where(x => x.TenSanPham.ToLower().Contains(keyword));
                }

                var data = query.OrderByDescending(x => x.Id).Take(30).Select(x => new {
                    x.Id,
                    x.TenSanPham,
                    x.Gia,
                    x.GiaKhuyenMai,
                    x.IsFlashSale,
                    x.GiaFlashSale,
                    x.AnhDaiDien,
                    SoLuongTon = x.SoLuong // Map SoLuong to SoLuongTon property for frontend compatibility temporarily, or update frontend to read SoLuong property. 
                    // Let's update frontend to read SoLuongTon as "SoLuong". 
                    // Wait, frontend expects "SoLuongTon". Changing property name there is cleaner.
                    // For now, let's keep keys as SoLuongTon in backend projection but value comes from SoLuong.
                }).ToList();

                return Json(new { success = true, data = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult ProcessOrder(POSOrderRequest request)
        {
            if (request == null || request.Cart == null || !request.Cart.Any())
            {
                return Json(new { success = false, message = "Giỏ hàng trống" });
            }

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var order = new DonHang
                    {
                        NgayDat = DateTime.Now,
                        TrangThai = 4, // Completed
                        DiaChiGiaoHang = "Mua tại quầy",
                        SoDienThoai = request.CustomerPhone ?? "Khách lẻ",
                        GhiChu = "Đơn hàng POS - Khách: " + (request.CustomerName ?? "Vãng lai"),
                        TongTien = request.TotalAmount
                    };

                    db.DonHangs.Add(order);
                    db.SaveChanges();

                    foreach (var item in request.Cart)
                    {
                        var product = db.SanPhams.Find(item.Id);
                        if (product != null)
                        {
                            if (product.SoLuong < item.Qty)
                            {
                                throw new Exception($"Sản phẩm {product.TenSanPham} không đủ hàng (Còn: {product.SoLuong})");
                            }

                            product.SoLuong -= item.Qty;
                            
                            var detail = new ChiTietDonHang
                            {
                                DonHangId = order.Id,
                                SanPhamId = product.Id,
                                SoLuong = item.Qty,
                                DonGia = item.Price
                            };
                            db.ChiTietDonHangs.Add(detail);
                        }
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    return Json(new { success = true, orderId = order.Id });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        public class POSOrderRequest
        {
            public string CustomerName { get; set; }
            public string CustomerPhone { get; set; }
            public decimal TotalAmount { get; set; }
            public List<POSCartItem> Cart { get; set; }
        }

        public class POSCartItem
        {
            public int Id { get; set; }
            public int Qty { get; set; }
            public decimal Price { get; set; }
        }
    }
}
