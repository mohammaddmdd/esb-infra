using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.IssueDocForPasargadToPod.Aggregator.Models.Shared;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Aggregator.Models.ResultModels
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
        public ResultData ResultData { get; set; }

        public static Result Create(ResultIssueDocument coreResult, ResultPodTransfer podResult)
        {
            return new Result()
            {
                IsSuccess = coreResult.RsCode ==1 && podResult.RsCode ==1 ,
                Message = coreResult.RsCode == 1 && podResult.RsCode == 1 ? ConstVariables.SuccessMsg : ConstVariables.UnKnownErrorMsg,
                RsCode = coreResult.RsCode == 1 && podResult.RsCode == 1 ? (int)RsCodeTypes.SuccessResult : (int)RsCodeTypes.UnknownError,
                TransactionId = coreResult?.TransactionId, 
                TransactionCode = coreResult?.TransactionCode,
                TransactionDate = coreResult?.Transactiondate,
                DocumentNumber = coreResult?.DocumentNumber,    
                ResultData = ResultData.Create(podResult)
            };
        }

    }
}
