using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Fanap.IPG.Common.InfoObject
{
    public class BillPaymentList
    {
        public List<BillPayInfo> BillPayInfos { get; set; }
    }

    public class BillPayInfo
    {
        public string BillId { get; set; }
        public string PaymentId { get; set; }
    }
}
