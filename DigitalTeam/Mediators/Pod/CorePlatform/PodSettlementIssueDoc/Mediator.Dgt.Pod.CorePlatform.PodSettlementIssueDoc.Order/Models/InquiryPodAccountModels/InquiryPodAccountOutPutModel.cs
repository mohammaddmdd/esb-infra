using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.Coreplatform.PodsettlementIssueDoc.Order.Models.InquiryPodAccountModels
{
    public class InquiryPodAccountOutPut
    {
        public string Sheba { get; set; }

        public string DepositNumber { get; set; }

        public string CardNumber { get; set; }

        public string UserId { get; set; }

        public string CellphoneNumber { get; set; }

        public string NationalCode { get; set; }

        public string Amount { get; set; }

        public string RequestUUId { get; set; }

        public string BranchCode { get; set; }

        public string Token { get; set; }


        public static InquiryPodAccountOutPut Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new InquiryPodAccountOutPut()
            {
                Sheba = inputRequest.SourceIban,
                Amount = inputRequest.Amount.ToSafeString()

            };
        }
    }
}
