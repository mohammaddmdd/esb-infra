using Mediator.SearchCustomerByNumber.Models.Responses;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.SearchCustomerByNumber.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Create(Message message)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode
            }.ToJson();
        }

        public static string Create(Message message, SearchRealCustomerResultVO responseModel, string nationalCode, bool isVersion2)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel, nationalCode, isVersion2)
            }.ToJson();
        }

        public static string Create(Message message, SearchLegalCustomerResultVO responseModel, string nationalCode, bool isVersion2)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel, nationalCode, isVersion2)
            }.ToJson();
        }

        public static string Create(Message message, ForeignRealCustomerResultVO responseModel, string nationalCode, bool isVersion2)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel, nationalCode, isVersion2)
            }.ToJson();
        }

        public static string Create(Message message, ForeignLegalCustomerResultVO responseModel, string nationalCode, bool isVersion2)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel, nationalCode, isVersion2)
            }.ToJson();
        }
    }
}