using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.GetSatnaReferenceNumberByTransactionCode.Models
{
    public class RequestModel
    {
        public string TransactionCode { get; set; }

    }
} 