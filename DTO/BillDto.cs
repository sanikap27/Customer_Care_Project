using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerCareProject
{
    public class BillDto
	{
        public int BillId { get; set; } // PK
        public int ServiceAccountId { get; set; } // FK
        public int BillingCycleId { get; set; } // FK

        public decimal Usage { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }

        //public ServiceAccount ServiceAccount { get; set; }
        //public BillingCycle BillingCycle { get; set; }
        //public ICollection<Adjustment> Adjustments { get; set; }
    }
}
