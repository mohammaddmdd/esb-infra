using System.Collections.Generic;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryResult.Models
{
    public class InternalResponseTest
    {
        public decimal? TotalBalance { get; set; }
        public decimal? AvailableBalance { get; set; }
        public int? AccountStatus { get; set; }
        public List<InternalPersonTest> Persons { get; set; }
    }
}
