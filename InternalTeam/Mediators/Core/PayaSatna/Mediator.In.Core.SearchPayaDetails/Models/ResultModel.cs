using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.Core.SearchPayaDetails.Models
{
    public interface IResponseBody { }
    public class ResultModel:IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultDataModel> ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, List<SearchAchDetailsVO> responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = ResultDataModel.Set(responseModels)
            }.ToJson();
        }
    }

   
}
