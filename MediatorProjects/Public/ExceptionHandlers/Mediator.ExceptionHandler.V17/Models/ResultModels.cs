
using Mediator.ExceptionHandler.V17.Models.SubModels;
using System.Collections.Generic;

namespace Mediator.ExceptionHandler.V17.Models
{
    public class Result
    {
        public string RequestedIban { get; set; }
        public string ReferenceNumber { get; set; }
        public string AccountNumber { get; set; }
        public string AccountStatus { get; set; }
        public string AccountComment { get; set; }
        public List<AccountOwner> AccountOwner { get; set; }
        public string PaymentCode { get; set; }
        public string PaymentCodeValid { get; set; }

        public static Result Create(string message, InputRequest inputRequest = null)
        {
            return new Result
            {
                RequestedIban = inputRequest?.Iban ?? string.Empty,
                ReferenceNumber = inputRequest?.ReferenceNumber ?? string.Empty,
                PaymentCode = inputRequest?.PaymentCode ?? string.Empty,
                AccountStatus = "06",
                AccountComment = message,
                AccountNumber = string.Empty,
                AccountOwner = new List<AccountOwner>() { new AccountOwner() },
                PaymentCodeValid = "0"
            };
        }
    }
}
