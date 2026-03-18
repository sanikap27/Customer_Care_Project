using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CustomerCareProject.Models
{
    public class ComplaintModel
    {
        [Key]
        public int ComplaintId { get; set; } // PK
        public int CustomerId { get; set; } // FK

        public string Category { get; set; }
        public string Description { get; set; }
        public DateTime LoggedDate { get; set; }
        public string Status { get; set; }

        public CustomerModel Customer { get; set; }
    }
}
