namespace Mediator.Ex.Wallet.CompleteDeCharge.Calculate.Models
{
    public class OutputRequest
    {        
        public string RequestNo { get; set; }

        public string HostKey { get; set; }

        public static OutputRequest Set(InputRequest inputRequest,string requestNo)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(requestNo))
                return null;

            return new OutputRequest()
            {
                RequestNo = requestNo,
                HostKey = inputRequest.HostKey
            };
        }
    }
}
