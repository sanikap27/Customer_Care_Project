using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerCareProject
{
    public class AdjustmentDto
	{
        public int AdjustmentId { get; set; } // PK
        public int BillId { get; set; } // FK

        public string Reason { get; set; } = string.Empty;
        public decimal AmountDelta { get; set; }
        public string? ApprovedBy { get; set; }
        public string? Status { get; set; }

        //public Bill Bill { get; set; }
    }
}
