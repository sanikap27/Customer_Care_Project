using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerCareProject
{
    public class ServiceRequestDto 
    {
        public int ServiceRequestId { get; set; }   // PK
        public int CustomerId { get; set; }  // FK

        public string RequestType { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }

        //public Customer Customer { get; set; }
    }
}
