using Mediator.BTM.GetFilteredPayaTransactionList.Models.SubModels;
using Mediator.BTM.GetFilteredPayaTransactionList.Shares;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.BTM.GetFilteredPayaTransactionList.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        internal static Result CreateUnsuccess(int rscode, string message)
        {
            return new Result
            {
                IsSuccess = false,
                RsCode = rscode,
                Message = message
            };
        }
    }
    public class SuccessResult : Result
    {
        public List<PayaTransactionResult> ResultData { get; set; }

        internal static SuccessResult Create(Message message, Response response)
        {
            if (message is null)
                return null;
            return new SuccessResult
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = response?.ResultData != null && response.ResultData.Any() ? response.ResultData.Select(PayaTransactionResult.Create).ToList() : null
            };
        }
    }
}
