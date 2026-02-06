using System.Collections.Generic;

namespace Mediator.Pichak.IssueCheque.SendSMS.Order.Models
{
    public class InputRequest
    {
        public List<AccountOwner> AccountOwners { get; set; }

        public string SayadId { get; set; }

        public long Amount { get; set; }

        public string DueDate { get; set; }
    }

    public class AccountOwner
    {
        public string IdCode { get; set; }
    }

    public class ResultInputRequest
    {
        public bool IsSuccess { get; set; }
    }
}
