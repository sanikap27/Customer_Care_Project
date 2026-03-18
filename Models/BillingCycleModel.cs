using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CustomerCareProject.Models
{
    public class BillingCycleModel
    {
        [Key]
        public int BillingCycleID { get; set; } // PK
        public string ServiceType { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public DateTime BillDate { get; set; }
        public string Status { get; set; }

        public ICollection<BillModel> Bills { get; set; }
    }
}
