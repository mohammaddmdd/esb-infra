namespace Mediator.Dgt.Pod.SSO.EditUser.Order.Models
{
    public class EditUserInputRequest
    {
        public string Identity { get; set; }

        public string IdentityType { get; set; }

        public string NationalCode { get; set; }

        public static EditUserInputRequest Create(string identity, string identityType, string nationalCode)
        {
            return new EditUserInputRequest
            {
                Identity = identity,
                IdentityType = identityType,
                NationalCode = nationalCode
            };
        }
    }
}