using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CustomerCareProject.Models
{
    public class CustomerReportModel
    {
        [Key]
        public int CustomerReportId { get; set; } // PK
        public string Scope { get; set; }
        public string Metrics { get; set; }
        public DateTime GeneratedDate { get; set; }
    }
}
