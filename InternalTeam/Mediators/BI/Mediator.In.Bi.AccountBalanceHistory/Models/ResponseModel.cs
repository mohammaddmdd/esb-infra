using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Bi.AccountBalanceHistory.Models
{
    public class ResponseModel
    {

        public List<Report> Report { get; set; }

    }

    public class Report
    {
        public string DEPOSIT_NUMBER { get; set; }
        public string BALANCE_DATE { get; set; }
        public string CURRENCY_ID { get; set; }
        public string TOTAL_AMOUNT { get; set; }
        public string TOTAL_AMOUNT_EQ { get; set; }
        public string errorCode { get; set; }
        public string errorMsg { get; set; }
    }
}
