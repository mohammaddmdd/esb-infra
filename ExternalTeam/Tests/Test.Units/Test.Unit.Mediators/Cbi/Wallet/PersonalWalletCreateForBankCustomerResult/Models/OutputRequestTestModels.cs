
namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomerResult.Models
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

    public class PersonalWalletOutputRequestTest
    {
        public string MobileNo { get; set; }
        public string NationalCode { get; set; }
        public string ProductID { get; set; }
        public string HostKey { get; set; }

        internal static PersonalWalletOutputRequestTest Create(InputRequestTest inputRequest, string mobileNo)
        {
            if (inputRequest == null || string.IsNullOrEmpty(mobileNo)) return null;

            return new PersonalWalletOutputRequestTest
            {
                MobileNo = mobileNo,
                NationalCode = inputRequest.NationalCode,
                ProductID = inputRequest.ProductID,
                HostKey = inputRequest.HostKey
            };
        }
    }
}
