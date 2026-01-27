using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class GioHangController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // Helper to get cart from Session
        private List<CartItem> GetCart()
        {
            List<CartItem> cart = Session["GioHang"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["GioHang"] = cart;
            }
            return cart;
        }

        // GET: GioHang
        public ActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        // Add to cart (AJAX)
        [HttpPost]
        public ActionResult ThemVaoGioJSON(int sanPhamId, int soLuong)
        {
            try
            {
                var sanPham = db.SanPhams.Find(sanPhamId);
                if (sanPham == null) return Json(new { success = false, message = "Sản phẩm không tồn tại" });

                var cart = GetCart();
                
                // Calculate Price
                decimal price = sanPham.Gia;
                if (sanPham.TrangThai && sanPham.IsFlashSale && sanPham.NgayKetThucFlashSale.HasValue && sanPham.NgayKetThucFlashSale.Value > DateTime.Now && sanPham.GiaFlashSale.HasValue)
                {
                    price = sanPham.GiaFlashSale.Value;
                }
                else if (sanPham.GiaKhuyenMai.HasValue && sanPham.GiaKhuyenMai.Value > 0)
                {
                    price = sanPham.GiaKhuyenMai.Value;
                }

                var item = cart.FirstOrDefault(x => x.SanPhamId == sanPhamId);
                if (item != null)
                {
                    item.SoLuong += soLuong;
                    item.Gia = price; // Update price if changed
                }
                else
                {
                    cart.Add(new CartItem
                    {
                        SanPhamId = sanPham.Id,
                        TenSanPham = sanPham.TenSanPham,
                        AnhDaiDien = sanPham.AnhDaiDien,
                        Gia = price,
                        SoLuong = soLuong
                    });
                }
                Session["GioHang"] = cart;

                return Json(new { 
                    success = true, 
                    message = "Thêm vào giỏ thành công!",
                    totalCount = cart.Sum(x => x.SoLuong),
                    totalAmount = cart.Sum(x => x.ThanhTien)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Remove from cart (AJAX)
        [HttpPost]
        public ActionResult XoaKhoiGioJSON(int sanPhamId)
        {
            try
            {
                var cart = GetCart();
                var item = cart.FirstOrDefault(x => x.SanPhamId == sanPhamId);
                if (item != null)
                {
                    cart.Remove(item);
                    Session["GioHang"] = cart;
                    return Json(new { 
                        success = true, 
                        message = "Đã xóa sản phẩm khỏi giỏ!",
                        totalCount = cart.Sum(x => x.SoLuong),
                        totalAmount = cart.Sum(x => x.ThanhTien)
                    });
                }
                return Json(new { success = false, message = "Sản phẩm không có trong giỏ hàng" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Add to cart
        public ActionResult ThemVaoGio(int sanPhamId, int soLuong)
        {
            var sanPham = db.SanPhams.Find(sanPhamId);
            if (sanPham != null)
            {
                var cart = GetCart();

                // Calculate Price (Flash Sale Priority)
                decimal price = sanPham.Gia;
                if (sanPham.TrangThai && sanPham.IsFlashSale && sanPham.NgayKetThucFlashSale.HasValue && sanPham.NgayKetThucFlashSale.Value > DateTime.Now && sanPham.GiaFlashSale.HasValue)
                {
                    price = sanPham.GiaFlashSale.Value;
                }
                else if (sanPham.GiaKhuyenMai.HasValue && sanPham.GiaKhuyenMai.Value > 0) 
                {
                    price = sanPham.GiaKhuyenMai.Value; // Support normal promo price if exists
                }

                var item = cart.FirstOrDefault(x => x.SanPhamId == sanPhamId);
                if (item != null)
                {
                    // Check stock limit for existing item update
                    if (sanPham.SoLuong < (item.SoLuong + soLuong))
                    {
                        // Logic for out of stock or limit reached? 
                        // For now just cap it or ignore
                        // Better to return some message but Redirect doesn't allow easy message without TempData
                    }
                    else
                    {
                        item.Gia = price; 
                        item.SoLuong += soLuong;
                    }
                }
                else
                {
                    if (sanPham.SoLuong >= soLuong)
                    {
                        cart.Add(new CartItem
                        {
                            SanPhamId = sanPham.Id,
                            TenSanPham = sanPham.TenSanPham,
                            AnhDaiDien = sanPham.AnhDaiDien,
                            Gia = price,
                            SoLuong = soLuong
                        });
                    }
                }
                Session["GioHang"] = cart;
            }
            return RedirectToAction("Index");
        }

        // Update cart (AJAX)
        [HttpPost]
        public ActionResult CapNhatGioHangJSON(int sanPhamId, int soLuong)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.SanPhamId == sanPhamId);
            if (item != null)
            {
                if (soLuong <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    // Check stock limit if needed
                    item.SoLuong = soLuong;
                }
            }
            Session["GioHang"] = cart;

            // Recalculate totals
            decimal subTotal = cart.Sum(x => x.ThanhTien);
            decimal discount = Session["DiscountAmount"] != null ? Convert.ToDecimal(Session["DiscountAmount"]) : 0;
            decimal total = subTotal - discount;
            if (total < 0) total = 0;

            return Json(new { 
                success = true, 
                sanPhamId = sanPhamId,
                newQuantity = item != null ? item.SoLuong : 0,
                newItemTotal = item != null ? item.ThanhTien : 0,
                newSubTotal = subTotal, 
                newTotal = total,
                cartCount = cart.Count
            });
        }

        // Update cart (Legacy)
        public ActionResult CapNhatGioHang(int sanPhamId, int soLuong)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.SanPhamId == sanPhamId);
            if (item != null)
            {
                item.SoLuong = soLuong;
            }
            Session["GioHang"] = cart;
            return RedirectToAction("Index");
        }

        // Apply Coupon
        [HttpPost]
        public ActionResult ApplyCoupon(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return RedirectToAction("Index");
            }

            var coupon = db.MaGiamGias.FirstOrDefault(x => x.MaCode == code && x.KichHoat);
            if (coupon != null)
            {
                if (coupon.HanSuDung < DateTime.Now)
                {
                    TempData["CouponError"] = "Mã giảm giá đã hết hạn!";
                }
                else if (coupon.SoLuong <= 0)
                {
                    TempData["CouponError"] = "Mã giảm giá đã hết số lượng!";
                }
                else
                {
                    // Valid Coupon
                    Session["CouponCode"] = coupon.MaCode;
                    Session["DiscountAmount"] = coupon.SoTienGiam;
                    TempData["CouponSuccess"] = $"Áp dụng mã {coupon.MaCode} thành công! Giảm {coupon.SoTienGiam:N0}đ";
                }
            }
            else
            {
                TempData["CouponError"] = "Mã giảm giá không tồn tại!";
            }

            return RedirectToAction("Index");
        }

        // Apply Coupon (AJAX)
        [HttpPost]
        public ActionResult ApplyCouponJSON(string code)
        {
            if (string.IsNullOrEmpty(code))
                return Json(new { success = false, message = "Vui lòng nhập mã giảm giá" });

            var coupon = db.MaGiamGias.FirstOrDefault(x => x.MaCode == code && x.KichHoat);
            if (coupon != null)
            {
                if (coupon.HanSuDung < DateTime.Now)
                    return Json(new { success = false, message = "Mã giảm giá đã hết hạn!" });
                
                if (coupon.SoLuong <= 0)
                    return Json(new { success = false, message = "Mã giảm giá đã hết số lượng!" });

                // Valid
                Session["CouponCode"] = coupon.MaCode;
                Session["DiscountAmount"] = coupon.SoTienGiam;

                // Recalc Total
                var cart = GetCart();
                decimal subTotal = cart.Sum(x => x.ThanhTien);
                decimal discount = coupon.SoTienGiam;
                decimal total = subTotal - discount;
                if (total < 0) total = 0;

                return Json(new { 
                    success = true, 
                    message = $"Áp dụng mã {coupon.MaCode} thành công!", 
                    discountAmount = discount,
                    newTotal = total 
                });
            }

            return Json(new { success = false, message = "Mã giảm giá không tồn tại!" });
        }

        // Remove Coupon
        public ActionResult RemoveCoupon()
        {
            Session["CouponCode"] = null;
            Session["DiscountAmount"] = null;
            return RedirectToAction("Index");
        }

        // Remove from cart
        public ActionResult XoaKhoiGio(int sanPhamId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.SanPhamId == sanPhamId);
            if (item != null)
            {
                cart.Remove(item);
            }
            Session["GioHang"] = cart;
            return RedirectToAction("Index");
        }

        // GET: Checkout
        public ActionResult ThanhToan()
        {
            var cart = GetCart();
            if (cart.Count == 0)
            {
                return RedirectToAction("Index");
            }

            // Auto-fill info if user is logged in
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.Identity.GetUserId();
                var user = db.Users.Find(userId);
                if (user != null)
                {
                    ViewBag.HoTen = user.HoTen;
                    ViewBag.DiaChi = user.DiaChi;
                    ViewBag.Email = user.Email;
                    // Phone number might be in user profile if added, assuming not for now or handled in view
                }
            }

            return View(cart);
        }

        // POST: Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThanhToan(string hoTen, string soDienThoai, string diaChi, string ghiChu, string paymentMethod)
        {
            var cart = GetCart();
            if (cart.Count == 0)
            {
                return RedirectToAction("Index");
            }

            try
            {
                var donHang = new DonHang();
                donHang.NgayDat = DateTime.Now;
                
                decimal subTotal = cart.Sum(x => x.ThanhTien);
                decimal discount = 0;
                if (Session["DiscountAmount"] != null)
                {
                    discount = Convert.ToDecimal(Session["DiscountAmount"]);
                }
                
                donHang.TongTien = subTotal - discount;
                if (donHang.TongTien < 0) donHang.TongTien = 0;

                donHang.TrangThai = 1; // ChoXacNhan
                donHang.DiaChiGiaoHang = diaChi;
                donHang.SoDienThoai = soDienThoai;
                donHang.GhiChu = ghiChu;
                donHang.IsPaymentOnline = (paymentMethod == "Banking" || paymentMethod == "Momo");

                if (User.Identity.IsAuthenticated)
                {
                    donHang.NguoiDungId = User.Identity.GetUserId();
                }

                db.DonHangs.Add(donHang);
                db.SaveChanges();

                foreach (var item in cart)
                {
                    // Stock Management Logic
                    var product = db.SanPhams.Find(item.SanPhamId);
                    if (product != null)
                    {
                        if (product.SoLuong < item.SoLuong)
                        {
                            throw new Exception($"Sản phẩm {product.TenSanPham} chỉ còn {product.SoLuong} sản phẩm. Vui lòng cập nhật giỏ hàng.");
                        }
                        product.SoLuong -= item.SoLuong; // Deduct stock
                        db.Entry(product).State = System.Data.Entity.EntityState.Modified;
                    }

                    var chiTiet = new ChiTietDonHang
                    {
                        DonHangId = donHang.Id,
                        SanPhamId = item.SanPhamId,
                        SoLuong = item.SoLuong,
                        DonGia = item.Gia
                    };
                    db.ChiTietDonHangs.Add(chiTiet);
                }
                
                // Deduct Coupon Usage if applicable
                if (Session["CouponCode"] != null)
                {
                    string code = Session["CouponCode"].ToString();
                    var coupon = db.MaGiamGias.FirstOrDefault(x => x.MaCode == code);
                    if(coupon != null)
                    {
                        coupon.SoLuong--;
                        db.Entry(coupon).State = System.Data.Entity.EntityState.Modified;
                    }
                }

                db.SaveChanges();

                // Clear cart and coupon
                Session["GioHang"] = null;
                Session["CouponCode"] = null;
                Session["DiscountAmount"] = null;

                // Redirect based on Payment Method
                if (paymentMethod == "Banking" || paymentMethod == "Momo")
                {
                    return RedirectToAction("Gateway", "Payment", new { orderId = donHang.Id, method = paymentMethod });
                }

                return RedirectToAction("OrderSuccess", new { id = donHang.Id });
            }
            catch (Exception ex)
            {
                // Log error
                ViewBag.Error = "Đã có lỗi xảy ra trong quá trình xử lý đơn hàng: " + ex.Message;
                return View(cart);
            }
        }

        public ActionResult OrderSuccess(int? id)
        {
            ViewBag.OrderId = id;
            return View();
        }

        // Partial view for cart widget in header
        public ActionResult CartWidget()
        {
            var cart = GetCart();
            return PartialView(cart);
        }

        // Mini Cart Sidebar
        public ActionResult MiniCart()
        {
            var cart = GetCart();
            return PartialView("_MiniCart", cart);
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
