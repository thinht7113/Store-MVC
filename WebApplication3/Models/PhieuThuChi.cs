using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("PhieuThuChis")]
    public class PhieuThuChi
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Loại Phiếu")]
        public bool LaPhieuThu { get; set; } // true: Thu, false: Chi

        [Required(ErrorMessage = "Vui lòng nhập số tiền")]
        [Display(Name = "Số Tiền")]
        public decimal SoTien { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập lý do")]
        [Display(Name = "Lý Do")]
        [StringLength(255)]
        public string LyDo { get; set; }

        [Display(Name = "Ghi Chú")]
        public string GhiChu { get; set; }

        [Display(Name = "Ngày Tạo")]
        public DateTime NgayTao { get; set; }

        [Display(Name = "Người Tạo")]
        public string NguoiTao { get; set; } 
    }
}
