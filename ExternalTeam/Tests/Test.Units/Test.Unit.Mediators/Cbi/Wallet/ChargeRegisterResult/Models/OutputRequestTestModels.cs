namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegisterResult.Models
{
    public class OutputRequestTest
    {
        public string MobileNo { get; set; }
        public string NationalCode { get; set; }
        public string HostKey { get; set; }

        internal static OutputRequestTest Create(InputRequestTest inputRequest, string mobileNo)
        {
            if (inputRequest == null || string.IsNullOrEmpty(mobileNo)) return null;

            return new OutputRequestTest
            {
                MobileNo = mobileNo,
                NationalCode = inputRequest.NationalCode,
                HostKey = inputRequest.HostKey
            };
        }
    }    
}
