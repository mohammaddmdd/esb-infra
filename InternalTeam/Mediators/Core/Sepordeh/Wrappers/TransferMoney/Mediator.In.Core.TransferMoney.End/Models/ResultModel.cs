using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.TransferMoney.End.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Set(ResponseModel responseModel)
        {
            ResultModel result = new()
            {
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
            };

            if (responseModel.IsSuccess)
            {
                result.ResultData = ResultDataModel.Create(responseModel);
            }

            return result.ToSafeJson();
        }
    }
}
