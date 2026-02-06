using System.ComponentModel;
using System.Collections.Generic;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Result.Models
{
    public class InternalAccountInquiryResponse
    {
        [Description("کل موجودی حساب")]
        public decimal TotalBalance { get; set; }

        [Description("موجودی قابل برداشت")]
        public decimal AvailableBalance { get; set; }

        [Description("وضعیت حساب")]
        public int AccountStatus { get; set; }

        [Description("دارندگان حساب")]
        public List<InternalPerson> Persons { get; set; }
    }
}
