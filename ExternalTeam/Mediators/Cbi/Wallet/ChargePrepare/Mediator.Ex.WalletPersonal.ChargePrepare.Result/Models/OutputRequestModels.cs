namespace Mediator.Ex.WalletPersonal.ChargePrepare.Result.Models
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
}
