namespace Mediator.In.Core.GroupPaymentTransferPaya.Wrapper.Models
{
    public static class OutputRequestModel
    {
        public static GroupPaymenAccountInfoInquiry CreateGroupPaymenAccountInfoInquiryRequest(string sourceDepNum, string isoCode, string branchCode)
        {
            return new GroupPaymenAccountInfoInquiry()
            {
                  SourceDepNum = sourceDepNum,
                  IsoCode = isoCode,
                  BranchCode = branchCode
            };
        }
    }
}