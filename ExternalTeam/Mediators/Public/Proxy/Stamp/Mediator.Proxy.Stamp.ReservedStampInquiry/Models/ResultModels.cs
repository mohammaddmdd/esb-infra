using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Proxy.Stamp.ReservedStampInquiry.Models.SubModels.ResultData;

namespace Mediator.Proxy.Stamp.ReservedStampInquiry.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(SitaadResponse response)
        {
            if (response is null)
                return null;

            return new Result
            {
                IsSuccess = response.IsSuccess,
                RsCode = response.RsCode,
                Message = response.Message,
                ResultData = ResultData.Create(response.ResultData)
            };
        }
    }
}
