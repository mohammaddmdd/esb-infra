namespace Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Input.Models.UsersIdentityModels
{
    public class UsersIdentityInput
    {
        public string IdentityType { get; set; }

        public string IdentityValue { get; set; }

        public static UsersIdentityInput Create(string identityType, string IdentityValue)
        {
            return new UsersIdentityInput()
            {
                IdentityType = identityType,
                IdentityValue = IdentityValue
            };
        }
    }
}