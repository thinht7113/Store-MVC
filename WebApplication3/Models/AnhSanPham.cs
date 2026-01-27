using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("AnhSanPham")]
    public class AnhSanPham
    {
        [Key]
        public int Id { get; set; }

        public int SanPhamId { get; set; }

        public string DuongDan { get; set; }

        public bool LaAnhChinh { get; set; }

        [ForeignKey("SanPhamId")]
        public virtual SanPham SanPham { get; set; }
    }
}
