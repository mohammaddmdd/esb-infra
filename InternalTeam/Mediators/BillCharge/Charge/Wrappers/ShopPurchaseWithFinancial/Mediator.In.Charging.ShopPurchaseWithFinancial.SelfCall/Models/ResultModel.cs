using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Charging.ShopPurchaseWithFinancial.SelfCall.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(Message message)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode
            }.ToJson();
        }

        public static string Create(Message message, ShopTopUpChargePurchaseResponseModel responseModel, string transactionCode, string documentNumber)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel, transactionCode, documentNumber)
            }.ToJson();
        }

        public static string Create(Message message, InquiryTransactionsDetailsResponseModel responseModel, string transactionCode, string documentNumber,
            string transactionId, string chargeType, string mobileNumber, string nationalCode)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel, transactionCode, documentNumber, transactionId, chargeType, mobileNumber, nationalCode)
            }.ToJson();
        }
    }
}
