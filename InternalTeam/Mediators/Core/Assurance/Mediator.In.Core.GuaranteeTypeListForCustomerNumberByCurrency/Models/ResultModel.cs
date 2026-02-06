using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.GuaranteeTypeListForCustomerNumberByCurrency.Models
{
    public interface IResponseBody { }
    public class ResultModel: IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        internal static string Create(Message message, GuaranteeFileAvailableCurrencyExternalVO responseModel = null)
        {
            return new ResultModel()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataModel.Create(responseModel)
            }.ToJson();
        }
    }
}
