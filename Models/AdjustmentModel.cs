using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CustomerCareProject.Models
{
    public class AdjustmentModel
    {
        [Key]
        public int AdjustmentId { get; set; } // PK
        public int BillId { get; set; } // FK

        public string Reason { get; set; }
        public decimal AmountDelta { get; set; }
        public string ApprovedBy { get; set; }
        public string Status { get; set; }

        public BillModel Bill { get; set; }
    }
}
