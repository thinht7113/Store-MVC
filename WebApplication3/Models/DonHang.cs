using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("DonHang")]
    public class DonHang
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Mã Người Dùng")]
        public string NguoiDungId { get; set; }

        [Display(Name = "Ngày Đặt")]
        public DateTime NgayDat { get; set; }

        [Display(Name = "Tổng Tiền")]
        public decimal TongTien { get; set; }

        [Display(Name = "Trạng Thái")]
        public int TrangThai { get; set; } // 1: ChoXacNhan, 2: DaXacNhan, 3: DangGiao, 4: HoanThanh, 5: Huy

        [Required]
        [Display(Name = "Địa Chỉ Giao Hàng")]
        public string DiaChiGiaoHang { get; set; }

        [Required]
        [Display(Name = "Số Điện Thoại")]
        public string SoDienThoai { get; set; }

        [Display(Name = "Ghi Chú")]
        public string GhiChu { get; set; }

        [ForeignKey("NguoiDungId")]
        public virtual ApplicationUser NguoiDung { get; set; }

        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
        
        // Payment Info
        public bool IsPaymentOnline { get; set; }
        [Display(Name = "Trạng Thái Thanh Toán")]
        public bool DaThanhToan { get; set; }
    }
}
