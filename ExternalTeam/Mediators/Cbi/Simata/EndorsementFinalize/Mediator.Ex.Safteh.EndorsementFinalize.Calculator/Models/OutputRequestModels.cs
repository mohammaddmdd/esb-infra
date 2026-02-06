namespace Mediator.Ex.Safteh.EndorsementFinalize.Calculator.Models
{
    public class OutputRequest
    {
        public string RequestId { get; set; }

        public string SignedPdf { get; set; }

        public string ClientInfo { get; set; }

        public static OutputRequest Set(BankSignInputRequest ssoInputRequest, InputRequest saftehInputRequest)
        {
            if (ssoInputRequest == null || ssoInputRequest.ResultData == null || saftehInputRequest == null) return null;

            return new OutputRequest
            {
                SignedPdf = ssoInputRequest.ResultData.SignedData,
                RequestId = saftehInputRequest.RequestId,
                ClientInfo = saftehInputRequest.ClientInfo
            };
        }
    }
}
