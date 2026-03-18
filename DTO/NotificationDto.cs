using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerCareProject
{
    public class NotificationDto
	{
        public int NotificationId { get; set; } // PK
        public int UserId { get; set; } // FK

        public string Message { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }

        //public User User { get; set; }
    }
}
