using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerCareProject
{
    public class CustomerDto    
    {
        public int CustomerId { get; set; } // PK
        public int UserId { get; set; } // FK

        public string CustomerType { get; set; }
        public string ContactInfo { get; set; }
        public string Status { get; set; }

        //public User User { get; set; }
        //public ICollection<ServiceAccount> ServiceAccounts { get; set; }
        //public ICollection<ServiceRequest> ServiceRequests { get; set; }
        //public ICollection<Complaint> Complaints { get; set; }
    }
}
