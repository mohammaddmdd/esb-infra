namespace Mediator.Ex.SaftehV3Hovita.Finalize.Calculator.Models
{
    public class OutputRequest
    {
        public string RequestId { get; set; }

        public string SignedPdf { get; set; }

        public string ClientInfo { get; set; }

        public string PromissoryId { get; set; }
                        
        public string TransactionId { get; set; }        

        public string UnSignedPdf { get; set; }

        public long PaymentId { get; set; }

        public static OutputRequest Set(BankSignInputRequest ssoInputRequest, SaftehInputRequest saftehInputRequest)
        {
            if (ssoInputRequest == null || saftehInputRequest == null) return null;

            return new OutputRequest
            {
                SignedPdf = ssoInputRequest.ResultData.SignedData,
                RequestId = saftehInputRequest.RequestId,
                ClientInfo = saftehInputRequest.ClientInfo,
                PaymentId = saftehInputRequest.PaymentId,
                PromissoryId = saftehInputRequest.PromissoryId,
                TransactionId = saftehInputRequest.TransactionId,
                UnSignedPdf = saftehInputRequest.UnSignedPdf
            };
        }
    }
}
