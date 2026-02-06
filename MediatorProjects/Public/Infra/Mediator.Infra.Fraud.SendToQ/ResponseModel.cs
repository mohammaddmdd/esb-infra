using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Infra.Fraud.SendToQ
{
    public class FraudResponse
    {
        public string TRANSACTIONID { get; set; }
        public string TRX_UUID { get; set; }
        public bool TRX_REJECTION { get; set; }
        public string CMS_TIMESTAMP { get; set; }
        public string TRX_RECEIVED { get; set; }
        public string RS_CODE { get; set; }
    }
}
