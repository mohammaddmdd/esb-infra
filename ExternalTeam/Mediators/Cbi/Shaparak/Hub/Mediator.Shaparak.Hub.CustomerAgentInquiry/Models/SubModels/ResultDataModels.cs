using Mediator.Shaparak.Hub.CustomerAgentInquiry.Extensions;

namespace Mediator.Shaparak.Hub.CustomerAgentInquiry.Models.SubModels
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

            return new ResultData()
            {
                AdditionalResponseData = response.AdditionalResponseData,
                Amount = response.Amount,
                ApprovalCode = response.ApprovalCode,
                RegistrationDate = response.RegistrationDate.ToSafeDateTime(),
                TrackingNumber = response.TrackingNumber
            };
        }
    }
}
