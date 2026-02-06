
namespace Mediator.Edgham.ChangeGhavaminPin1Card.Models
{
    public class OutputRequest
    {
        public AuthenticationInfo AuthenticationInfo { get; set; }
        public string CardNumber { get; set; }
        public string NewPin { get; set; }
        public string OldPin { get; set; }

        public static OutputRequest Create(string userName,string password,string branchCode ,string cardNumber,string oldPin, string newPin)
        {
            return new OutputRequest
            {
                AuthenticationInfo = AuthenticationInfo.Set(userName, password, branchCode),
                CardNumber = cardNumber,
                NewPin = newPin,
                OldPin = oldPin
            };
        }
    }

    public class AuthenticationInfo
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string BranchCode { get; set; }    

        public static AuthenticationInfo Set(string userName, string password, string branchCode)
        {

            return new AuthenticationInfo
            {
                UserName=userName,
                Password=password,
                BranchCode=branchCode
            };
        }
    }
}
