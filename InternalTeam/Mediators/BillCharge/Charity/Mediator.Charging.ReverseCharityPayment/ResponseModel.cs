namespace Mediator.Charging.ReverseCharityPayment
{

    public class ResponseModel
    {
        public string Guid { get; set; }
        public string RsCode { get; set; }
        public string Error { get; set; }
        public string ReferenceNo { get; set; }
        public string TraceNo { get; set; }
        public string ReceivedDt { get; set; }
    }
}