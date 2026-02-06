namespace Mediator.Ex.Wallet.RegisterDeCharge.Calculate.Models
{
    public class OutputRequest
    {        
        public string RequestNo { get; set; }

        public string PersonalWalletAccountNo { get; set; }

        public string DepositeNo { get; set; }

        public long Amount { get; set; }

        public string Description { get; set; }

        public string HostKey { get; set; }

        public static OutputRequest Set(InputRequest inputRequest, string requestNo)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(requestNo))
                return null;

            return new OutputRequest()
            {
                Amount = inputRequest.Amount,
                Description = inputRequest.Description,
                DepositeNo = inputRequest.DepositeNo,
                PersonalWalletAccountNo = inputRequest.PersonalWalletAccountNo,
                HostKey = inputRequest.HostKey,
                RequestNo = requestNo,
            };
        }
    }
}
