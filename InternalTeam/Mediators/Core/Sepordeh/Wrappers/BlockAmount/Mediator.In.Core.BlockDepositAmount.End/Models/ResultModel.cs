using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.In.Core.BlockDepositAmount.End.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string TransactionDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BlockOrUnBlockLetterId { get; set; }

        public static string Create(ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
                TransactionDate = responseModel.IsSuccess? responseModel.ResultData.TransactionDate: DateTime.Now.ToString().ToPersianDateWithFormat("yyyy/MM/dd-HH:mm.ss.fff"),
                BlockOrUnBlockLetterId = responseModel.IsSuccess ? responseModel.ResultData?.TraceNumber: null

            }.ToJson();
        }
    }
}
