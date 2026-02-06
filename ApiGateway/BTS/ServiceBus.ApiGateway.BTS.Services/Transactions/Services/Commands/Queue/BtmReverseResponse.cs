using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Services
{
    public class BtmReverseResponse
    {
        public IEnumerable<object> Data { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
    }
}