using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace CustomerCareProject.Models
{
    public class NotificationModel
    {
        [Key]
        public int NotificationId { get; set; } // PK
        public int UserId { get; set; } // FK

        public string Message { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }

        public UserModel User { get; set; }
    }
}
