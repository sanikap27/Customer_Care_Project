using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerCareProject
{
    public class ServiceOrderDto
	{
        public int ServiceOrderId { get; set; } // PK
        public int ServiceAccountId { get; set; } // FK
        public int PremiseId { get; set; } // FK

        public string OrderType { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string Status { get; set; }

        //public ServiceAccount ServiceAccount { get; set; }
       // public Premise Premise { get; set; }
    }
}
