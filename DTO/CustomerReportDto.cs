using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerCareProject
{
    public class CustomerReportDto
	{
        public int CustomerReportId { get; set; } // PK
        public string Scope { get; set; }
        public string Metrics { get; set; }
        public DateTime GeneratedDate { get; set; }
    }
}
