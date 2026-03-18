using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerCareProject
{
    public class PremiseDto
    {
        public int PremiseId { get; set; } // PK
        public string Address { get; set; }
        public string Region { get; set; }
        public string MeterId { get; set; }
        public string Status { get; set; }

        //public ICollection<ServiceOrder> ServiceOrders { get; set; }

    }
}
