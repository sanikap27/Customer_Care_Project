using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerCareProject
{
    public class ServiceAccountDto
    {
        public int ServiceAccountId { get; set; } // PK
        public int CustomerId { get; set; } // FK

        public string ServiceType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; }

        //public Customer Customer { get; set; }
        //public ICollection<ServiceOrder> ServiceOrders { get; set; }
        //public ICollection<Bill> Bills { get; set; }
    }
}
