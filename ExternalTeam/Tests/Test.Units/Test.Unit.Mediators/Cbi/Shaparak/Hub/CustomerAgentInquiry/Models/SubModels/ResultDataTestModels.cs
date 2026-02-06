using Test.Unit.Mediators.Cbi.Shaparak.Hub.CustomerAgentInquiry.Extensions;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CustomerAgentInquiry.Models.SubModels
{
    public class ResultDataTest
    {
        public string TrackingNumber { get; set; }

        public string RegistrationDate { get; set; }

        public string AdditionalResponseData { get; set; }

        public long? Amount { get; set; }

        public string ApprovalCode { get; set; }

        public static ResultDataTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new ResultDataTest()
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
