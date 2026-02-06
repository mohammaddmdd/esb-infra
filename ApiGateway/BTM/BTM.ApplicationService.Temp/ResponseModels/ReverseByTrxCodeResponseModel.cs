using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.ResponseModels
{
    public class ReverseByTrxCodeResponseModel
    {
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string DocNumber { get; set; }
        public string SecondDocNumber { get; set; }
        public string TransactionCode { get; set; }
    }
}
