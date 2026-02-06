using System.Collections.Generic;

namespace Fanap.IPG.Common
{
    public class WholeBill
    {
        public decimal TotalDecimal { get; set; }
        public List<StepBillInfo> StepBillInfos { get; set; }

        public WholeBill()
        {
            TotalDecimal = 0;
            StepBillInfos = new List<StepBillInfo>();
        }
    }

}
