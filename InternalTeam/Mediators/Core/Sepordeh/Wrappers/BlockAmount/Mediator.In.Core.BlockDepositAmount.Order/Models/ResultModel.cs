using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.BlockDepositAmount.Order.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public string TransactionDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BlockOrUnBlockLetterId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(ResponseModel responseModel)
        {
            return new ResultModel
            {
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
                TransactionDate =  responseModel.ResultData?.Result?.CreationDate.ToPersianDateWithFormat("yyyy/MM/dd-HH:mm.ss.fff"),
                BlockOrUnBlockLetterId = responseModel.IsSuccess ? responseModel.ResultData?.Result?.Id.ToSafeString() : null,
                ErrorList = responseModel.ErrorList != null && responseModel.ErrorList.Any() ? responseModel.ErrorList : null
            }.ToJson();
        }
    }
}
