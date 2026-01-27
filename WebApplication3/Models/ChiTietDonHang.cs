using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("ChiTietDonHang")]
    public class ChiTietDonHang
    {
        [Key]
        public int Id { get; set; }

        public int DonHangId { get; set; }

        public int SanPhamId { get; set; }

        public decimal DonGia { get; set; }

        public int SoLuong { get; set; }

        [ForeignKey("DonHangId")]
        public virtual DonHang DonHang { get; set; }

        [ForeignKey("SanPhamId")]
        public virtual SanPham SanPham { get; set; }
    }
}
