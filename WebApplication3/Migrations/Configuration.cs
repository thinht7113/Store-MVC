namespace WebApplication3.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using Microsoft.AspNet.Identity;
    using Microsoft.AspNet.Identity.EntityFramework;
    using WebApplication3.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<WebApplication3.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(WebApplication3.Models.ApplicationDbContext context)
        {
            // 1. Roles & Admin User
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));

            if (!roleManager.RoleExists("Admin")) roleManager.Create(new IdentityRole("Admin"));
            if (!roleManager.RoleExists("User")) roleManager.Create(new IdentityRole("User"));

            if (userManager.FindByName("admin") == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@gmail.com",
                    HoTen = "Administrator",
                    NgayTao = DateTime.Now,
                    DiaChi = "System Admin"
                };
                var result = userManager.Create(adminUser, "Password@123");
                if (result.Succeeded) userManager.AddToRole(adminUser.Id, "Admin");
            }

            // 2. Categories (DanhMucs)
            var categories = new List<DanhMuc>
            {
                new DanhMuc { TenDanhMuc = "Điện Thoại", BiDanh = "dien-thoai", ThuTu = 1, TrangThai = true, NgayTao = DateTime.Now },
                new DanhMuc { TenDanhMuc = "Laptop", BiDanh = "laptop", ThuTu = 2, TrangThai = true, NgayTao = DateTime.Now },
                new DanhMuc { TenDanhMuc = "Máy Tính Bảng", BiDanh = "tablet", ThuTu = 3, TrangThai = true, NgayTao = DateTime.Now },
                new DanhMuc { TenDanhMuc = "Phụ Kiện", BiDanh = "phu-kien", ThuTu = 4, TrangThai = true, NgayTao = DateTime.Now }
            };
            categories.ForEach(c => context.DanhMucs.AddOrUpdate(x => x.BiDanh, c));
            context.SaveChanges();

            // 3. Products (SanPhams) - Generate 40 items
            if (context.SanPhams.Any())
            {
                return; // Stop seeding if products already exist to avoid duplicates
            }

            var phoneCat = context.DanhMucs.FirstOrDefault(c => c.BiDanh == "dien-thoai");
            var laptopCat = context.DanhMucs.FirstOrDefault(c => c.BiDanh == "laptop");
            var tabletCat = context.DanhMucs.FirstOrDefault(c => c.BiDanh == "tablet");

            var products = new List<SanPham>();
            string[] brands = { "Apple", "Samsung", "Xiaomi", "Oppo", "Sony", "Dell", "HP", "Asus", "Acer", "Lenovo" };
            Random rand = new Random();

            for (int i = 1; i <= 40; i++)
            {
                string brand = brands[rand.Next(brands.Length)];
                int price = rand.Next(2, 50) * 1000000;
                bool isLaptop = i > 25;
                bool isTablet = i > 20 && i <= 25;
                var cat = isLaptop ? laptopCat : (isTablet ? tabletCat : phoneCat);
                string name = isLaptop ? $"{brand} Laptop Gaming {i}" : (isTablet ? $"{brand} Tablet Ultra {i}" : $"{brand} Smartphone Pro {i}");
                string imgParams = isLaptop ? "Laptop" : (isTablet ? "Tablet" : "Smartphone");
                
                products.Add(new SanPham
                {
                    TenSanPham = name,
                    BiDanh = SlugGenerator.GenerateSlug(name) + "-" + i,
                    Gia = price,
                    GiaKhuyenMai = i % 3 == 0 ? (int?)(price * 0.9) : null,
                    SoLuong = rand.Next(10, 100),
                    MoTa = $"Sản phẩm công nghệ hàng đầu từ {brand}. Thiết kế sang trọng, hiệu năng mạnh mẽ.",
                    MoTaChiTiet = "<p>Thông số kỹ thuật đang cập nhật...</p>",
                    AnhDaiDien = $"https://placehold.co/300x300/e9ecef/495057?text={imgParams}+{i}",
                    TrangThai = true,
                    NoiBat = i % 5 == 0,
                    Moi = i > 30,
                    DanhMucId = cat.Id,
                    NgayTao = DateTime.Now.AddDays(-rand.Next(1, 100))
                });
            }
            products.ForEach(p => context.SanPhams.AddOrUpdate(x => x.TenSanPham, p));
            context.SaveChanges();

            // 4. Banners (QuangCaos)
             var banners = new List<QuangCao>
            {
                new QuangCao { TieuDe = "Siêu Sale Mùa Hè", NoiDung = "Giảm giá đến 50%", HinhAnh = "https://placehold.co/1200x400/3f51b5/ffffff?text=Summer+Sale", ThuTu = 1, HienThi = true, LienKet = "#" },
                new QuangCao { TieuDe = "Công Nghệ Mới", NoiDung = "Khám phá bộ sưu tập mới", HinhAnh = "https://placehold.co/1200x400/e9ecef/495057?text=Tech+Collection", ThuTu = 2, HienThi = true, LienKet = "#" },
                new QuangCao { TieuDe = "Laptop Gaming", NoiDung = "Chiến game cực đỉnh", HinhAnh = "https://placehold.co/1200x400/212529/ffffff?text=Gaming+Laptop", ThuTu = 3, HienThi = true, LienKet = "#" }
            };
            banners.ForEach(b => context.QuangCaos.AddOrUpdate(x => x.TieuDe, b));
            context.SaveChanges();

            // 5. Flash Sale Slots & Items
            // Create Slots if not exist
            var slots = new List<FlashSaleSlot>
            {
                // Slot 1: Ended (Yesterday)
                new FlashSaleSlot { 
                    StartTime = DateTime.Now.Date.AddDays(-1).AddHours(9), 
                    EndTime = DateTime.Now.Date.AddDays(-1).AddHours(21), 
                    IsActive = true, 
                    Description = "09:00 - 21:00" 
                },
                // Slot 2: Active NOW (Today 00:00 - 23:59) - Ensure coverage for demo
                new FlashSaleSlot { 
                    StartTime = DateTime.Now.Date, 
                    EndTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1), 
                    IsActive = true, 
                    Description = "Đang Diễn Ra" 
                },
                // Slot 3: Upcoming (Tomorrow)
                new FlashSaleSlot { 
                    StartTime = DateTime.Now.Date.AddDays(1).AddHours(9), 
                    EndTime = DateTime.Now.Date.AddDays(1).AddHours(21), 
                    IsActive = true, 
                    Description = "09:00 - 21:00" 
                }
            };

            foreach (var s in slots)
            {
                var existing = context.FlashSaleSlots.FirstOrDefault(x => x.StartTime == s.StartTime && x.EndTime == s.EndTime);
                if (existing == null)
                {
                    context.FlashSaleSlots.Add(s);
                }
            }
            context.SaveChanges();

            // Add Products to Active Slot
            var activeSlot = context.FlashSaleSlots.FirstOrDefault(x => x.Description == "Đang Diễn Ra");
            if (activeSlot != null)
            {
                // Pick 6 random products
                var flashSaleProducts = context.SanPhams.Take(6).ToList();
                foreach (var p in flashSaleProducts)
                {
                    // Ensure relation exists
                    if (!activeSlot.SanPhams.Any(x => x.Id == p.Id))
                    {
                        activeSlot.SanPhams.Add(p);
                        p.GiaFlashSale = (decimal)(p.Gia * 0.7m); // 30% off
                        p.SoLuongFlashSale = 10;
                        p.DaBanFlashSale = 0;
                        context.Entry(p).State = EntityState.Modified;
                    }
                }
                context.SaveChanges();
            }
        }
    }

    // Simple Slug Helper
    public static class SlugGenerator
    {
        public static string GenerateSlug(string str)
        {
            str = str.ToLower();
            str = System.Text.RegularExpressions.Regex.Replace(str, @"[^a-z0-9\s-]", "");
            str = System.Text.RegularExpressions.Regex.Replace(str, @"\s+", " ").Trim();
            str = System.Text.RegularExpressions.Regex.Replace(str, @"\s", "-"); 
            return str;
        }
    }
}
