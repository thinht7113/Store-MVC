using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("QuangCao")]
    public class QuangCao
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề quảng cáo")]
        [Display(Name = "Tiêu Đề")]
        public string TieuDe { get; set; }

        [Display(Name = "Hình Ảnh")]
        public string HinhAnh { get; set; }

        [Display(Name = "Nội Dung")]
        public string NoiDung { get; set; }

        [Display(Name = "Liên Kết")]
        public string LienKet { get; set; }

        [Display(Name = "Thứ Tự")]
        public int ThuTu { get; set; }

        [Display(Name = "Hiển Thị")]
        public bool HienThi { get; set; }
    }
}
