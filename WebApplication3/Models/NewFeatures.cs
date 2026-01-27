using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web.Mvc;

namespace WebApplication3.Models
{
    [Table("BinhLuan")]
    public class BinhLuan
    {
        [Key]
        public int Id { get; set; }

        public int SanPhamId { get; set; }
        
        [StringLength(128)]
        public string NguoiDungId { get; set; }

        [Required]
        [Display(Name = "Nội Dung")]
        public string NoiDung { get; set; }

        [Display(Name = "Số Sao")] // 1-5
        public int SoSao { get; set; }

        [Display(Name = "Ngày Đánh Giá")]
        public DateTime NgayTao { get; set; }

        [Display(Name = "Đã Duyệt")]
        public bool DaDuyet { get; set; }

        [ForeignKey("SanPhamId")]
        public virtual SanPham SanPham { get; set; }

        [ForeignKey("NguoiDungId")]
        public virtual ApplicationUser NguoiDung { get; set; }
    }

    [Table("MaGiamGia")]
    public class MaGiamGia
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Mã Code")]
        public string MaCode { get; set; }

        [Display(Name = "Số Tiền Giảm")]
        public decimal SoTienGiam { get; set; }

        [Display(Name = "Số Lượng")]
        public int SoLuong { get; set; }

        [Display(Name = "Hạn Sử Dụng")]
        public DateTime HanSuDung { get; set; }

        [Display(Name = "Kích Hoạt")]
        public bool KichHoat { get; set; }
    }
}
