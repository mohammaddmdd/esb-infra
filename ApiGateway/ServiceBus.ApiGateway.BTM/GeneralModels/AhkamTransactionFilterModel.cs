using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.GeneralModels
{
    public class AhkamTransactionFilterModel
    {
        public string LetterNumber { get; set; }
        public string AccountNumber { get; set; }
        public string PersonCode { get; set; }
        public string RequestId { get; set; }
    }
}
