using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.GuaranteeFileCurrencyListByCustomerNumber.Models
{
    public interface IResponseBody { }
    public class ResultModel: IResponseBody
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        internal static string Create(Message message, GuaranteeFileAvailableCurrencyExternalVO responseModel = null) => new ResultModel()
        {
            IsSuccess = message.RsCode == 1,
            RsCode = message.RsCode,
            Message = message.FaMessage,
            ResultData = ResultDataModel.Create(responseModel?.GuaranteeTypeCurrencyExternalVOList)
        }.ToJson();

    }
}
