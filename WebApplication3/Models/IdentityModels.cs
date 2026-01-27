using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Display(Name = "Họ Tên")]
        public string HoTen { get; set; }
        [Display(Name = "Địa Chỉ")]
        public string DiaChi { get; set; }
        [Display(Name = "Ngày Tạo")]
        public DateTime NgayTao { get; set; }

        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<FlashSaleSlot> FlashSaleSlots { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<AnhSanPham> AnhSanPhams { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public DbSet<QuangCao> QuangCaos { get; set; }
        public DbSet<TinTuc> TinTucs { get; set; }
        public DbSet<BinhLuan> BinhLuans { get; set; }
        public DbSet<MaGiamGia> MaGiamGias { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<PhieuNhap> PhieuNhaps { get; set; }
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }

        public DbSet<CauHinh> CauHinhs { get; set; }
        public DbSet<DanhGia> DanhGias { get; set; }
        public DbSet<YeuThich> YeuThichs { get; set; }
        public DbSet<NewsletterSubscription> NewsletterSubscriptions { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<PhieuThuChi> PhieuThuChis { get; set; }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }
    }
}
