namespace Mediator.Ex.WalletPersonal.CreateForBankCustomer.Result.Models
{
    public class AuthenticationOutputRequest
    {
        public string MobileNo { get; set; }
        public string NationalCode { get; set; }
        public string HostKey { get; set; }

        internal static AuthenticationOutputRequest Create(InputRequest inputRequest, string mobileNo)
        {
            if (inputRequest == null || string.IsNullOrEmpty(mobileNo)) return null;

            return new AuthenticationOutputRequest
            {
                MobileNo = mobileNo,
                NationalCode = inputRequest.NationalCode,
                HostKey = inputRequest.HostKey
            };
        }
    }

    public class PersonalWalletOutputRequest
    {
        public string MobileNo { get; set; }
        public string NationalCode { get; set; }
        public string ProductID { get; set; }
        public string HostKey { get; set; }

        internal static PersonalWalletOutputRequest Create(InputRequest inputRequest, string mobileNo)
        {
            if (inputRequest == null || string.IsNullOrEmpty(mobileNo)) return null;

            return new PersonalWalletOutputRequest
            {
                MobileNo = mobileNo,
                NationalCode = inputRequest.NationalCode,
                ProductID = inputRequest.ProductID,
                HostKey = inputRequest.HostKey
            };
        }
    }
}
