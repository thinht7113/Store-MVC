using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("ChatMessage")]
    public class ChatMessage
    {
        [Key]
        public int Id { get; set; }

        [StringLength(128)]
        public string SenderId { get; set; } // UserId or SessionId

        [StringLength(255)]
        public string SenderName { get; set; }

        [StringLength(128)]
        public string ReceiverId { get; set; } // "Admin" or UserId

        public string Message { get; set; }

        public bool IsRead { get; set; }

        public DateTime Timestamp { get; set; }
    }
}
