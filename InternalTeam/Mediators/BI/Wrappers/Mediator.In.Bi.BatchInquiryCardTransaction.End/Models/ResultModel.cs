using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Bi.BatchInquiryCardTransaction.End.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }

        public static string Create(Message message, List<ResponseModel> responseModels)
        {
            var resultModel = new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
            if (responseModels.Any())
            {
                resultModel.ResultData = responseModels.SelectMany(response => response.ResultData).ToList();
            }
            return resultModel.ToJson();
        }
    }
}
