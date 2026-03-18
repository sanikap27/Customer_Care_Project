using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CustomerCareProject.Models
{
    public class CustomerModel
    {
        [Key]
        public int CustomerId { get; set; } // PK
        public int UserId { get; set; } // FK

        public string CustomerType { get; set; }
        public string ContactInfo { get; set; }
        public string Status { get; set; }

        public UserModel User { get; set; }
        public ICollection<ServiceAccountModel> ServiceAccounts { get; set; }
        public ICollection<ServiceRequestModel> ServiceRequests { get; set; }
        public ICollection<ComplaintModel> Complaints { get; set; }
    }
}
