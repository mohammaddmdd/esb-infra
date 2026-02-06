namespace Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPayment.Order.Models
{    
    public class OutputRequest
    {
        public string RequestId { get; set; }

        public string ClientInfo { get; set; }

        public long PaymentId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, long paymentId)
        {
            if (inputRequest is null) return null;
            return new OutputRequest
            {
                RequestId = inputRequest.RequestId,
                ClientInfo = inputRequest.ClientInfo,
                PaymentId = paymentId
            };
        }
    }    
}
