namespace Mediator.Charging.TopUpChargeReverse
{
    public class BcpRequestModel
    {
        public string Sender { get; set; }

        public string Guid { get; set; }

        public string ProductId { get; set; }

        public string TraceNo { get; set; }

        public string ReferenceNo { get; set; }
        public string TopupType { get; set; }

    }


}
