namespace Mediator.Dgt.Pod.Coreplatform.PodsettlementIssueDoc.Order.Models.InquiryPodTokenModels
{
    public class InquiryPodTokenOutPut
    {
        public string PodToken { get; set; }

        public static InquiryPodTokenOutPut Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new InquiryPodTokenOutPut()
            {
                PodToken = inputRequest.PodToken

            };
        }
    }
}
