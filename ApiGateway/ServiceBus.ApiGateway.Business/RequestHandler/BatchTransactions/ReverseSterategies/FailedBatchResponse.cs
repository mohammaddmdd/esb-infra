using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.ReverseSterategies
{
    public class FailedBatchResponse
    {
        public FailedBatchResponse() 
        {
            FailedRsCode = 0;
            ShouldReverseBatch = false;
            FailedMessage = string.Empty;
            ErrorList = new List<ErrorItems>();
        }
        public int FailedRsCode { get; set; }
        public string FailedMessage { get; set; }
        public List<ErrorItems> ErrorList { get; set; }
        public bool ShouldReverseBatch { get; set; }
    }
}
