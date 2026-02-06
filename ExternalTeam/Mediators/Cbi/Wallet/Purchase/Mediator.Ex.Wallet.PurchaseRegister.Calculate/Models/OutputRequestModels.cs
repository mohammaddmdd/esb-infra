
namespace Mediator.Ex.Wallet.PurchaseRegister.Calculate.Models
{
    public class OutputRequest
    {
        public string RequestNo { get; set; }

        public string PersonalWalletAccountNo { get; set; }

        public string CommercialWalletAccountNo { get; set; }

        public int? TerminalID { get; set; }

        public long Amount { get; set; }

        public string Description { get; set; }

        public string NationalCode { get; set; }

        public string HostKey { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string requestNo)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(requestNo))
                return null;
            return new OutputRequest
            {
                HostKey = inputRequest.HostKey,
                RequestNo = requestNo,
                CommercialWalletAccountNo = inputRequest.CommercialWalletAccountNo,
                PersonalWalletAccountNo = inputRequest.PersonalWalletAccountNo,
                Amount = inputRequest.Amount,
                Description = inputRequest.Description,
                NationalCode = inputRequest.NationalCode,
                TerminalID = inputRequest.TerminalID
            };
        }
    }
}
