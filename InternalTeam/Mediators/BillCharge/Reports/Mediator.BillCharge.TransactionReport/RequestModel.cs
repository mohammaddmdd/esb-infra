using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.BillCharge.TransactionReport
{
    [Serializable]
    public class RequestModel
    {
        public string Guid { get; set; }
        public string ProductIdList { get; set; }
        public string Type { get; set; }
        public string PAN { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }
}
