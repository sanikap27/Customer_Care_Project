using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CustomerCareProject.Models
{
    public class BillModel
    {
        [Key]
        public int BillId { get; set; } // PK
        public int ServiceAccountId { get; set; } // FK
        public int BillingCycleId { get; set; } // FK

        public decimal Usage { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }

        public ServiceAccountModel ServiceAccount { get; set; }
        public BillingCycleModel BillingCycle { get; set; }
        public ICollection<AdjustmentModel> Adjustments { get; set; }
    }
}
