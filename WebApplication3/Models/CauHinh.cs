using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("CauHinh")]
    public class CauHinh
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Tên Website")]
        public string TenWebsite { get; set; }

        [Display(Name = "Logo URL")]
        public string Logo { get; set; }

        [Display(Name = "Icon URL")]
        public string Icon { get; set; }

        [Display(Name = "Số Điện Thoại")]
        public string SoDienThoai { get; set; }

        [Display(Name = "Email Liên Hệ")]
        public string Email { get; set; }

        [Display(Name = "Địa Chỉ")]
        public string DiaChi { get; set; }

        [Display(Name = "Map URL (Iframe)")]
        public string BanDo { get; set; }

        [Display(Name = "Facebook Link")]
        public string Facebook { get; set; }

        [Display(Name = "Zalo Link")]
        public string Zalo { get; set; }

        [Display(Name = "Youtube Link")]
        public string Youtube { get; set; }

        // Cấu hình Thanh Toán
        [Display(Name = "Tên Ngân Hàng")]
        public string NganHang { get; set; }

        [Display(Name = "Số Tài Khoản")]
        public string SoTaiKhoan { get; set; }

        [Display(Name = "Chủ Tài Khoản")]
        public string ChuTaiKhoan { get; set; }
        
        [Display(Name = "Nội Dung Chuyển Khoản")]
        public string NoiDungChuyenKhoan { get; set; }

        [Display(Name = "Ảnh QR Code")]
        public string AnhQrCode { get; set; }

        [Display(Name = "Thông Báo Mới")]
        public string ThongBaoMoi { get; set; }
    }
}
