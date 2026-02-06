using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Charging.ShopTopUPChargeReverse
{
    public class ResponseModel
    {
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string ReceivedDt { get; set; }
        public string EChargeId { get; set; }
        public string Guid { get; set; }
        public string RsCode { get; set; }
        public string Error { get; set; }

    }
}
