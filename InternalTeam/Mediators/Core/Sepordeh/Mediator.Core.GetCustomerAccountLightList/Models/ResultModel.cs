using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Core.GetCustomerAccountLightList.Models
{
    public interface IResponseBody { }

    public class SimplifyResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<SimplifyResultDataModel> ResultData { get; set; }

        public static string SetResultSimplify(Message message, CustomerAccountsLightVO responseModel = null)
        {
            return new SimplifyResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.CreateSimplifyMoldel(responseModel)
            }.ToJson();
        }
    }


    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultDataModel> ResultData { get; set; }

        public static string SetResult(Message message, CustomerAccountsLightVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel)
            }.ToJson();
        }
    }
}