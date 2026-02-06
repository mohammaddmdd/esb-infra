namespace Mediator.Charging.InqueryCharityPayment
{

    public class ResponseModel
    {
        public string Guid { get; set; }
        public string RsCode { get; set; }
        public string Error { get; set; }
        public string CompanyName { get; set; }
        public int TerminalType { get; set; }
        public decimal Amount { get; set; }
        public string CompanyNameEn { get; set; }
        public long ProductId { get; set; }
        public string ReceivedDt { get; set; }
        public int CompanyCode { get; set; }
    }
}