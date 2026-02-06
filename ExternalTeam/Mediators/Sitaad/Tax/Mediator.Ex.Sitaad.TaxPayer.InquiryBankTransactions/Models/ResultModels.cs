using ResultData = Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

namespace Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, string referenceNumber, List<Response> response)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.RecordNotFoundGeneral,
                ResultData =  ResultData.Create(response,referenceNumber) 
            };
        }
    }
}
