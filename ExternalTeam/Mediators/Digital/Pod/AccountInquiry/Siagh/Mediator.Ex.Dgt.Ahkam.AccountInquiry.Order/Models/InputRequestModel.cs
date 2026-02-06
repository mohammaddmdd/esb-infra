using System.ComponentModel;

namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Order.Models
{
    public class InputRequest
    {
        [Description("شماره حساب بصورت شبا")]
        public string AccountNumber { get; set; }
    }
}
