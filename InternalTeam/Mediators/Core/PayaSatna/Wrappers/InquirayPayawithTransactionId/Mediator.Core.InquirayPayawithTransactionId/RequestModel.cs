using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.InquirayPayawithTransactionId
{
    public class RequestModel
    {
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string EndToEndId { get; set; }

    }
} 