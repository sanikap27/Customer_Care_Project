using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerCareProject
{
    public class BillingCycleDto
	{
        public int BillingCycleID { get; set; } // PK
        public string ServiceType { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public DateTime BillDate { get; set; }
        public string Status { get; set; }

       // public ICollection<Bill> Bills { get; set; }
    }
}
