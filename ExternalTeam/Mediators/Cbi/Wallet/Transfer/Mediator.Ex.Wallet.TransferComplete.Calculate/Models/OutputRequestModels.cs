
namespace Mediator.Ex.Wallet.TransferComplete.Calculate.Models
{
    public class OutputRequest
    {
        public string RequestNo { get; set; }
        public string HostKey { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string requestNo)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(requestNo))
                return null;
            return new OutputRequest
            {
                HostKey = inputRequest.HostKey,
                RequestNo = requestNo,
            };
        }
    }
}
