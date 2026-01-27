using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("NewsletterSubscriptions")]
    public class NewsletterSubscription
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Ngày Đăng Ký")]
        public DateTime SubscribedDate { get; set; }

        [Display(Name = "Trạng Thái")]
        public bool IsActive { get; set; }

        public NewsletterSubscription()
        {
            SubscribedDate = DateTime.Now;
            IsActive = true;
        }
    }
}
