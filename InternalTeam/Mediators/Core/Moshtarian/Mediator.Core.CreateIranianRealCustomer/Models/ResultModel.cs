using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Core.CreateIranianRealCustomer.Models
{
    internal class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? UpdateCellPhoneVerificationStatus { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? VerifiedCellPhoneNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsEnable { get; set; }

        public static string Create(Message message, ResponseModel responseModel = null)
        {
            var resultModel = new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };

            if (responseModel != null)
            {
                resultModel.CustomerNumber = responseModel.CustomerNumber;
                resultModel.UpdateCellPhoneVerificationStatus = responseModel.UpdateCellPhoneVerificationStatus.ToSafeBool();
                resultModel.VerifiedCellPhoneNumber = responseModel.VerifiedCellPhoneNumber.ToSafeBool();
                resultModel.IsEnable = responseModel.IsEnable.ToSafeBool();
            }

            return resultModel.ToJson();
        }
    }
}
