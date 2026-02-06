namespace Mediator.Ex.Wallet.ChargeRegister.Result.Models
{
    public class OutputRequest
    {
        public string MobileNo { get; set; }
        public string NationalCode { get; set; }
        public string HostKey { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest, string mobileNo)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                MobileNo = mobileNo,
                NationalCode = inputRequest.NationalCode,
                HostKey = inputRequest.HostKey
            };
        }
    }
}
