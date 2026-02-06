using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GroupPaymentInquiryFromCore.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Create(Message message,List<ResponseModel> responseModel = null, string reportType =null, EsbTransactionInfo esbTransactionInfo =null)
        {
            var result = responseModel?.FirstOrDefault();
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = reportType == null?null: reportType == "Batch" ? (ResultDataModel)ResultDataModelBatch.Create(result, esbTransactionInfo) :
                reportType == "Record" ? ResultDataModelRecord.Create(result) :
                ResultDataModelPaging.Create(responseModel)

            }.ToJson();
        }
    }
}
