
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.TaxInvoice.InquiryByReferenceId.Shares;
using EsbResultData = Mediator.Ex.TaxInvoice.InquiryByReferenceId.Models.SubModels.ResultData;

namespace Mediator.Ex.TaxInvoice.InquiryByReferenceId.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }

        internal static Result Create(Message message, List<Response> response = null)
        {
            if (message is null)
                return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.RecordNotFoundGeneral,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = EsbResultData.Create(response)
            };
        }
    }
}
