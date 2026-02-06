namespace Mediator.Ex.Pod.UsersIdentity.Order.Models
{
    public class UsersIdentityInputRequest
    {
        public string IdentityType { get; set; }

        public string IdentityValue { get; set; }

        public static UsersIdentityInputRequest Create(string identityType, string IdentityValue)
        {
            return new UsersIdentityInputRequest()
            {
                IdentityType = identityType,
                IdentityValue = IdentityValue
            };
        }
    }
}