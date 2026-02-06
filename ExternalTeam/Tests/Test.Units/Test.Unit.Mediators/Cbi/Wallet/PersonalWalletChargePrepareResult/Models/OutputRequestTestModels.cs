namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepareResult.Models
{
    public class AuthenticationOutputRequestTest
    {
        public string MobileNo { get; set; }
        public string NationalCode { get; set; }
        public string HostKey { get; set; }

        internal static AuthenticationOutputRequestTest Create(InputRequestTest inputRequest, string mobileNo)
        {
            if (inputRequest == null || string.IsNullOrEmpty(mobileNo)) return null;

            return new AuthenticationOutputRequestTest
            {
                MobileNo = mobileNo,
                NationalCode = inputRequest.NationalCode,
                HostKey = inputRequest.HostKey
            };
        }
    }    
}
