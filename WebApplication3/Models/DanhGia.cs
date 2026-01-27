using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("DanhGia")]
    public class DanhGia
    {
        [Key]
        public int Id { get; set; }

        public int SanPhamId { get; set; }
        public string NguoiDungId { get; set; }

        [Range(1, 5)]
        public int SoSao { get; set; }

        [Required]
        public string NoiDung { get; set; }

        public DateTime NgayTao { get; set; }

        [ForeignKey("SanPhamId")]
        public virtual SanPham SanPham { get; set; }

        [ForeignKey("NguoiDungId")]
        public virtual ApplicationUser NguoiDung { get; set; }
    }
}
