using System;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryResult.Models
{
    public class UnsuccessResultTest
    {
        public int? ErrorCode { get; set; }
        public string ErrorMessage { get; set; }

        internal static UnsuccessResultTest Create(InternalAccountInquiryTest internalAccountInquiry)
        {
            return new UnsuccessResultTest
            {
                ErrorMessage = internalAccountInquiry.ErrorMessage,
                ErrorCode = internalAccountInquiry.ErrorCode,
            };
        }
    }
}
