using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CustomerCareProject.Models
{
    public class ServiceOrderModel
    {
        [Key]
        public int ServiceOrderId { get; set; } // PK
        public int ServiceAccountId { get; set; } // FK
        public int PremiseId { get; set; } // FK

        public string OrderType { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string Status { get; set; }

        public ServiceAccountModel ServiceAccount { get; set; }
        public PremiseModel Premise { get; set; }
    }
}
