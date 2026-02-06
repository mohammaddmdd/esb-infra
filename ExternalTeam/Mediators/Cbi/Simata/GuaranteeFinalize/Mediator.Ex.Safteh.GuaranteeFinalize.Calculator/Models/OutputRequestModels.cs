namespace Mediator.Ex.Safteh.GuaranteeFinalize.Calculator.Models
{
    public class OutputRequest
    {
        public string RequestId { get; set; }

        public string SignedPdf { get; set; }

        public string ClientInfo { get; set; }

        public static OutputRequest Set(BankSignInputRequest ssoInputRequest, SaftehInputRequest saftehInputRequest)
        {
            if (ssoInputRequest == null || saftehInputRequest == null) return null;

            return new OutputRequest
            {
                SignedPdf = ssoInputRequest.ResultData.SignedData,
                RequestId = saftehInputRequest.RequestId,
                ClientInfo = saftehInputRequest.ClientInfo
            };
        }
    }
}
