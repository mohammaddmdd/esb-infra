

using Mediator.Proxy.SabteAsnad.GetLatestInfoV2.Models.SubModels;
using Microsoft.AspNetCore.Http.HttpResults;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Proxy.SabteAsnad.GetLatestInfoV2.Models
{
    public interface IResultData { }
    public class SuccessSitaadResult : IResultData
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SuccessResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static SuccessSitaadResult SuccessCreate(SitaadResponse response)
        {
            if (response is null)
                return null;
            return new SuccessSitaadResult
            { 
                RsCode = response.RsCode,
                IsSuccess = response.IsSuccess,
                Message = response.Message,
                ResultData = SuccessResultData.Create(response.ResultData),
            };
        }
    }

    public class UnSuccessSitaadResult : IResultData
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public UnSuccessResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static UnSuccessSitaadResult UnsuccessCreate(SitaadResponse response)
        {
            if (response is null)
                return null;
            return new UnSuccessSitaadResult
            {
                RsCode = response.RsCode,
                IsSuccess = response.IsSuccess,
                Message = response.Message,
                ResultData = UnSuccessResultData.Create(response.ResultData),
            };
        }
    }
}
