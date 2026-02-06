using System.Collections.Generic;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryResult.Models
{
    public class SuccessResultTest
    {
        public decimal? TotalBalance { get; set; }
        public decimal? AvailableBalance { get; set; }
        public int? AccountStatus { get; set; }
        public List<PersonTest> Persons { get; set; }
        public static SuccessResultTest Create(InternalAccountInquiryTest internalAccountInquiry)
        {
            if (internalAccountInquiry == null)
                return null;
            return new SuccessResultTest
            {
                AccountStatus = internalAccountInquiry.AccountStatus,
                AvailableBalance = internalAccountInquiry.AvailableBalance,
                Persons = PersonTest.CreateList(internalAccountInquiry.Persons),
                TotalBalance = internalAccountInquiry.TotalBalance,
            };
        }
    }
}
