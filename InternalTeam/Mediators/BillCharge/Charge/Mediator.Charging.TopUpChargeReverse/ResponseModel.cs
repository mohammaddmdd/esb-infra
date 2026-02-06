namespace Mediator.Charging.TopUpChargeReverse
{
    public class ResponseModel
    {
        public string Amount { get; set; }
        public string PAN { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string ReceivedDt { get; set; }
        public string TerminalType { get; set; }

    }
}
