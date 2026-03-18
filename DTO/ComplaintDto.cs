using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerCareProject.DTO

{
    public class ComplaintDto
	{
        public int ComplaintId { get; set; } // PK
        public int CustomerId { get; set; } // FK

        public string Category { get; set; }
        public string Description { get; set; }
        public DateTime LoggedDate { get; set; }
        public string Status { get; set; }

    //    public Customer Customer { get; set; }
    }
}
