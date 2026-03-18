using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CustomerCareProject.Models
{
    public class PremiseModel
    {
        [Key]
        public int PremiseId { get; set; } // PK
        public string Address { get; set; }
        public string Region { get; set; }
        public string MeterId { get; set; }
        public string Status { get; set; }

        public ICollection<ServiceOrderModel> ServiceOrders { get; set; }

    }
}
