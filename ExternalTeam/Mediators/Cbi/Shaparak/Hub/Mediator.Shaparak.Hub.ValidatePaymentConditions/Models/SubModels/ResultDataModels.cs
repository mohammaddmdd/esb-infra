using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Shaparak.Hub.ValidatePaymentConditions.Extensions;

namespace Mediator.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels
{
    public class ResultData
    {
        public string TrackingNumber { get; set; }        
        public string RegistrationDate { get; set; }
        public string AdditionalResponseData { get; set; }
        public long? Amount { get; set; }
        public string ApprovalCode { get; set; }

        public static ResultData Set(Response response)
        {
            if (response == null) return null;

            return new ResultData
            {
                TrackingNumber = response.TrackingNumber,                
                RegistrationDate = response.RegistrationDate.ToSafeDateTime(),
                Amount = response.Amount,
                AdditionalResponseData = response.AdditionalResponseData,
                ApprovalCode = response.ApprovalCode
            };
        }
    }
}
