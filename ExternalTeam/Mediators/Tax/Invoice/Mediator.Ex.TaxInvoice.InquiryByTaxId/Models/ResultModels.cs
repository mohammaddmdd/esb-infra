
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using EsbResultData = Mediator.Ex.TaxInvoice.InquiryByTaxId.Models.SubModels.ResultData;
using Mediator.Ex.TaxInvoice.InquiryByTaxId.Shares;

namespace Mediator.Ex.TaxInvoice.InquiryByTaxId.Models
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