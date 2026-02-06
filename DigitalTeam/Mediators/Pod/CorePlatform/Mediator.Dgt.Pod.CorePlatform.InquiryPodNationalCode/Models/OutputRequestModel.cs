namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodNationalCode.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                {"depositNumberOrIban" , inputRequest.DepositNumberOrIban},
            };

            return queryString;
        }

    }
}
