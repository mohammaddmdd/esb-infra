using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Result.Models
{
    public class SuccessResult : Result
    {
        [Description("کل موجودی حساب")]
        public decimal? TotalBalance { get; set; }

        [Description("موجودی قابل برداشت")]
        public decimal? AvailableBalance { get; set; }

        [Description("وضعیت حساب")]
        public int? AccountStatus { get; set; }

        [Description("دارندگان حساب")]
        public List<PersonResult> Persons { get; set; }
        public static SuccessResult Create(InternalAccountInquiryResponse internalAccountInquiry, List<PersonResult> people)
        {
            if (internalAccountInquiry == null)
                return null;
            return new SuccessResult
            {
                AccountStatus = internalAccountInquiry.AccountStatus,
                AvailableBalance = internalAccountInquiry.AvailableBalance,
                Persons = people,
                TotalBalance = internalAccountInquiry.TotalBalance,
            };
        }
    }
}
