using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryResult.Models
{
    public class InternalAccountInquiryTest:InternalErrorTest
    {
        public decimal TotalBalance { get; set; }
        public decimal AvailableBalance { get; set; }
        public int AccountStatus { get; set; }
        public List<InternalPersonTest> Persons { get; set; }
    }
}
