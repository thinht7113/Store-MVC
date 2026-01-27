using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web.Mvc;

namespace WebApplication3.Models
{
    [Table("TinTuc")]
    public class TinTuc
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [StringLength(250)]
        [Display(Name = "Tiêu Đề")]
        public string TieuDe { get; set; }

        [StringLength(250)]
        [Display(Name = "Hình Ảnh")]
        public string HinhAnh { get; set; }

        [StringLength(500)]
        [Display(Name = "Tóm Tắt")]
        public string TomTat { get; set; }

        [AllowHtml]
        [Display(Name = "Nội Dung")]
        public string NoiDung { get; set; }

        [Display(Name = "Ngày Tạo")]
        public DateTime NgayTao { get; set; }

        [Display(Name = "Hiển Thị")]
        public bool HienThi { get; set; }
    }
}
