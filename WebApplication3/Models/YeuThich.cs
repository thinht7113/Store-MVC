using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("YeuThich")]
    public class YeuThich
    {
        [Key]
        public int Id { get; set; }

        public string NguoiDungId { get; set; }

        public int SanPhamId { get; set; }

        public DateTime NgayTao { get; set; }

        [ForeignKey("NguoiDungId")]
        public virtual ApplicationUser NguoiDung { get; set; }

        [ForeignKey("SanPhamId")]
        public virtual SanPham SanPham { get; set; }
    }
}
