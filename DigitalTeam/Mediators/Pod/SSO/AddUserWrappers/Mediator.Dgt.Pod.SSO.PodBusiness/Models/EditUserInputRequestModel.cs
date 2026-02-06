namespace Mediator.Dgt.Pod.SSO.PodBusiness.Models
{
    public class EditUserInputRequest
    {
        public string Identity { get; set; }

        public string IdentityType { get; set; }

        public string NationalCode { get; set; }

        public static EditUserInputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new EditUserInputRequest
            {
                Identity = inputRequest.PhoneNumber,
                IdentityType = inputRequest.IdentityType,
                NationalCode = inputRequest.NationalCode
            };
        }
    }
}