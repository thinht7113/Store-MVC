using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web.Mvc;

namespace WebApplication3.Models
{
    [Table("SanPham")]
    public class SanPham
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        [Display(Name = "Tên Sản Phẩm")]
        public string TenSanPham { get; set; }

        [StringLength(255)]
        [Display(Name = "Bí Danh")]
        public string BiDanh { get; set; }

        [Display(Name = "Danh Mục")]
        public int DanhMucId { get; set; }

        [Display(Name = "Giá Bán")]
        public decimal Gia { get; set; }

        [Display(Name = "Giá Khuyến Mãi")]
        public decimal? GiaKhuyenMai { get; set; }

        [Display(Name = "Giá Gốc")]
        public decimal? GiaGoc { get; set; }

        [Display(Name = "Số Lượng")]
        public int SoLuong { get; set; }



        [StringLength(500)]
        [Display(Name = "Mô Tả")]
        public string MoTa { get; set; }

        [StringLength(500)]
        [Display(Name = "Mô Tả Ngắn")]
        public string MoTaNgan { get; set; }

        [AllowHtml]
        [Display(Name = "Chi Tiết Sản Phẩm")]
        public string MoTaChiTiet { get; set; }

        [AllowHtml]
        [Display(Name = "Chi Tiết (Cũ)")]
        public string ChiTiet { get; set; }

        [Display(Name = "Nổi Bật")]
        public bool NoiBat { get; set; }

        [Display(Name = "Mới")]
        public bool Moi { get; set; }

        [Display(Name = "Bán Chạy")]
        public bool BanChay { get; set; }

        [Display(Name = "Ảnh Đại Diện")]
        public string AnhDaiDien { get; set; }

        [Display(Name = "Trạng Thái")]
        public bool TrangThai { get; set; }

        public DateTime NgayTao { get; set; }

        [Display(Name = "Lượt Xem")]
        public int LuotXem { get; set; }

        // Flash Sale Properties
        [Display(Name = "Là Flash Sale")]
        public bool IsFlashSale { get; set; }

        [Display(Name = "Giá Flash Sale")]
        public decimal? GiaFlashSale { get; set; }

        [Display(Name = "Kết Thúc Flash Sale")]
        public DateTime? NgayKetThucFlashSale { get; set; }

        [Display(Name = "Số Lượng Flash Sale")]
        public int SoLuongFlashSale { get; set; }

        [Display(Name = "Đã Bán Flash Sale")]
        public int DaBanFlashSale { get; set; }

        [Display(Name = "Khung Giờ Flash Sale")]
        public int? FlashSaleSlotId { get; set; }

        [ForeignKey("FlashSaleSlotId")]
        public virtual FlashSaleSlot FlashSaleSlot { get; set; }

        [ForeignKey("DanhMucId")]
        public virtual DanhMuc DanhMuc { get; set; }

        public virtual ICollection<AnhSanPham> AnhSanPhams { get; set; }
        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public virtual ICollection<BinhLuan> BinhLuans { get; set; }

        [NotMapped]
        public int SoLuongDaBan { get; set; }
    }
}
