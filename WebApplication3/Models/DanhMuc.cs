using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("DanhMucs")]
    public class DanhMuc
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(100, ErrorMessage = "Tên danh mục không được quá 100 ký tự")]
        [Display(Name = "Tên Danh Mục")]
        public string TenDanhMuc { get; set; }

        [StringLength(100)]
        [Display(Name = "Bí Danh")]
        public string BiDanh { get; set; }

        [Display(Name = "Danh Mục Cha")]
        public int? DanhMucChaId { get; set; }

        [Display(Name = "Thứ Tự")]
        public int ThuTu { get; set; }

        [Display(Name = "Trạng Thái")]
        public bool TrangThai { get; set; }

        [Display(Name = "Ngày Tạo")]
        public DateTime NgayTao { get; set; }

        public virtual ICollection<SanPham> SanPhams { get; set; }
    }
}
