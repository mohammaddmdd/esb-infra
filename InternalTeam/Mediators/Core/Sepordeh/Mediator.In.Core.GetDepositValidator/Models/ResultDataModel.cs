
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetDepositValidator.Models
{
    public class ResultDataModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IsActive { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] 
        public string IsValidDeposit { get; set; }

        public static ResultDataModel Set(DepositValidationInfoVO depositValidationInfo)
        {
            return depositValidationInfo == null ? null : new ResultDataModel
            {
                IsActive = depositValidationInfo.IsActive,
                IsValidDeposit = depositValidationInfo.IsValidDeposit
            };
        }
    }
}