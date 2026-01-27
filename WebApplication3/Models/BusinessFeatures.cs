using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("NhaCungCaps")]
    public class NhaCungCap
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tên Nhà Cung Cấp")]
        public string TenNhaCungCap { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Số Điện Thoại")]
        public string SoDienThoai { get; set; }

        [Display(Name = "Địa Chỉ")]
        public string DiaChi { get; set; }

        public virtual ICollection<PhieuNhap> PhieuNhaps { get; set; }
    }

    [Table("PhieuNhaps")]
    public class PhieuNhap
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Nhà Cung Cấp")]
        public int NhaCungCapId { get; set; }

        [Display(Name = "Ngày Nhập")]
        public DateTime NgayNhap { get; set; }

        [Display(Name = "Tổng Tiền")]
        public decimal TongTien { get; set; }

        [Display(Name = "Người Lập")]
        public string NguoiLap { get; set; }

        [Display(Name = "Ghi Chú")]
        public string GhiChu { get; set; }

        [ForeignKey("NhaCungCapId")]
        public virtual NhaCungCap NhaCungCap { get; set; }

        public virtual ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
    }

    [Table("ChiTietPhieuNhaps")]
    public class ChiTietPhieuNhap
    {
        [Key]
        public int Id { get; set; }

        public int PhieuNhapId { get; set; }

        public int SanPhamId { get; set; }

        [Display(Name = "Số Lượng")]
        public int SoLuong { get; set; }

        [Display(Name = "Giá Nhập")]
        public decimal GiaNhap { get; set; }

        [Display(Name = "Thành Tiền")]
        public decimal ThanhTien { get; set; }

        [ForeignKey("PhieuNhapId")]
        public virtual PhieuNhap PhieuNhap { get; set; }

        [ForeignKey("SanPhamId")]
        public virtual SanPham SanPham { get; set; }
    }
}
