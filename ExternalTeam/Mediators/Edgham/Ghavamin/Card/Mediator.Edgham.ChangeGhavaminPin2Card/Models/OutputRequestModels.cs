using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Edgham.ChangeGhavaminPin2Card.Models
{
    public class OutputRequest
    {
        public AuthenticationInfo AuthenticationInfo { get; set; }
        public string CardNumber { get; set; }
        public string OldPin { get; set; }
        public string NewPin2 { get; set; }
        public static OutputRequest Set(string userName, string password, string branchCode, string cardNumber, string oldPin, string newPin2)
        {
            return new OutputRequest
            {
                AuthenticationInfo = AuthenticationInfo.Set(userName, password, branchCode),
                CardNumber = cardNumber,
                OldPin = oldPin,
                NewPin2 = newPin2,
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
                UserName = userName,
                Password = password,
                BranchCode = branchCode
            };
        }
    }
}
