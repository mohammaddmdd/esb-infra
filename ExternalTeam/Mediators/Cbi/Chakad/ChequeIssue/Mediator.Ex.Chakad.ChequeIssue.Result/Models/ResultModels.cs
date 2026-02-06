using Mediator.Ex.Chakad.ChequeIssue.Result.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.ChequeIssue.Result.Models
{
    public class EsbResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static EsbResult Create(Response response, string chakadCode)
        {
            if (response == null)
                return null;

            return new EsbResult
            {
                IsSuccess = response.IsSuccess,
                Message = response.Message,
                RsCode = response.RsCode,
                ErrorList = response.ErrorList,
                ResultData = ResultData.Create(response, chakadCode)
            };
        }
    }
}
