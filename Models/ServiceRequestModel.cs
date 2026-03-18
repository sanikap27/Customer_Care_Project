using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CustomerCareProject.Models
{
    public class ServiceRequestModel
    {
        [Key]
        public int ServiceRequestId { get; set; }   // PK
        public int CustomerId { get; set; }  // FK

        public string RequestType { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }

        public CustomerModel Customer { get; set; }
    }
}
