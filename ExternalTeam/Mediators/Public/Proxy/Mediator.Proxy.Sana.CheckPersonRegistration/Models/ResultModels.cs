using Mediator.Proxy.Sana.CheckPersonRegisteration.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Proxy.Sana.CheckPersonRegisteration.Models
{
    public class Result
    { 
    
    }
    
    public class SanaResult : Result
    {
        public string ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public object Exception { get; set; }

        public object ExceptionMessage { get; set; }

        public object ExceptionString { get; set; }

        public object ExceptionResultType { get; set; }

        public bool? ResultValue { get; set; }

        public static SanaResult Set(Response response)
        { 
            if(response?.ResultData is null)
                return null;

            return new SanaResult
            {
                ResultValue = response.ResultData.ResultInquiry is null ? false : response.ResultData.ResultInquiry,
                ErrorCode = response.ResultData.ErrorCode,
                ErrorMessage = response.ResultData.ErrorMessage,
            };
        }
    }

    public class SitaadResult : Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> Errors { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static SitaadResult Set(Response response)
        {
            if (response is null)
                return null;

            return new SitaadResult
            {
                IsSuccess = response.IsSuccess ,
                RsCode = response.RsCode,
                Message = response.Message,               
                ResultData = ResultData.Create(response)
            };
        }
    }
}
