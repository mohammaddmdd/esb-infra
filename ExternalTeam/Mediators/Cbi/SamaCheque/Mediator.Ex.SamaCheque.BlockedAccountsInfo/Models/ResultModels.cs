using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.SamaCheque.BlockedAccountsInfo.Shared;
using ResultData = Mediator.Ex.SamaCheque.BlockedAccountsInfo.Models.SubModels.ResultData;

namespace Mediator.Ex.SamaCheque.BlockedAccountsInfo.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }        

        public string Message { get; set; }        

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Set(Message message, GetBlockedAccountsByIdChequeResult response, List<ErrorItem> errorList=null)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errorList,
                ResultData = ResultData.Set(response)               
            };
        }
    }
}
