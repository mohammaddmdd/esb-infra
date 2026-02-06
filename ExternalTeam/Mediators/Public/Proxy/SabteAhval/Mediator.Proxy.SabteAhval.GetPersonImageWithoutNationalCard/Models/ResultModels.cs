using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Proxy.SabteAhval.GetPersonImageWithoutNationalCard.Models.SubModels;

namespace Mediator.Proxy.SabteAhval.GetPersonImageWithoutNationalCard.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Response response)
        {
            if (response is null)
                return null;

            return new Result
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.IsSuccess,
                ResultData = ResultData.Set(response.ResultData?.Image)
            };
        }
    }
}
