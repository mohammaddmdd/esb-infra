using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Bi.AccountAverage.Models
{
    public class ResponseModel
    {
        public List<Report> Report { get; set; }
    }

    public class Report
    {
        public string deposit_number { get; set; }
        public string currency_id { get; set; }
        public string avg_total_amount_eq { get; set; }
        public string avg_total_amount { get; set; }
        public string errorCode { get; set; }
        public string errorMsg { get; set; }
    }
}
