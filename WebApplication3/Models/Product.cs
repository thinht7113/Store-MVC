using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web.Mvc;

namespace WebApplication3.Models
{
    [Table("Products")]
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Slug { get; set; }

        public int CategoryId { get; set; }

        public decimal Price { get; set; }

        public decimal? OriginalPrice { get; set; }

        public int Quantity { get; set; }

        [StringLength(500)]
        public string ShortDescription { get; set; }

        [AllowHtml]
        public string Detail { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsNew { get; set; }

        public bool IsBestSeller { get; set; }

        public string Image { get; set; }

        public bool Status { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        public virtual ICollection<ProductImage> ProductImages { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
