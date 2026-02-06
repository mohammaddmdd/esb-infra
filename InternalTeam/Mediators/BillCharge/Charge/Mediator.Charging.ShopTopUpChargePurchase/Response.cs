namespace Mediator.Charging.ShopTopUpChargePurchase
{
    public class Response
    {
        public string ChargeType { get; set; }

        public string Amount { get; set; }

        public string MobileNumber { get; set; }

        public string NationalCode { get; set; }

        public string PAN { get; set; }

        public string TraceNo { get; set; }

        public string ReferenceNo { get; set; }

        public string ReceivedDt { get; set; }

        public string Guid { get; set; }

        public string TerminalType { get; set; }

        public string TransactionId { get; set; }

        public string EchargeId { get; set; }

        public string RsCode { get; set; }

        public string Error { get; set; }
    }
}
