using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.GetStatus
{
    public class RequestModel
    {
        public string MobileNumber { get; set; }
        public string TxnId { get; set; }
        public string TransactionId { get; set; }
    }
}
