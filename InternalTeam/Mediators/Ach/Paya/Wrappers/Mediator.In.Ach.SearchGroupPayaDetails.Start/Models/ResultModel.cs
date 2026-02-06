using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.Ach.SearchGroupPayaDetails.Start.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Create(ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
                ResultData = ResultDataModel.Create(responseModel)
            }.ToJson();
        }
    }
}