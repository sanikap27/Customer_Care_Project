using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CustomerCareProject.Models
{
    public class ServiceAccountModel
    {
        [Key]
        public int ServiceAccountId { get; set; } // PK
        public int CustomerId { get; set; } // FK

        public string ServiceType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; }

        public CustomerModel Customer { get; set; }
        public ICollection<ServiceOrderModel> ServiceOrders { get; set; }
        public ICollection<BillModel> Bills { get; set; }
    }
}
