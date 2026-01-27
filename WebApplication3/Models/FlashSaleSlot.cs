using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("FlashSaleSlot")]
    public class FlashSaleSlot
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Thời gian bắt đầu")]
        public DateTime StartTime { get; set; }

        [Required]
        [Display(Name = "Thời gian kết thúc")]
        public DateTime EndTime { get; set; }

        [Display(Name = "Trạng thái")]
        public bool IsActive { get; set; }

        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [NotMapped]
        public string StatusLabel 
        { 
            get 
            {
                if (DateTime.Now < StartTime) return "Sắp diễn ra";
                if (DateTime.Now >= StartTime && DateTime.Now <= EndTime) return "Đang diễn ra";
                return "Đã kết thúc";
            }
        }

        public virtual ICollection<SanPham> SanPhams { get; set; }
    }
}
