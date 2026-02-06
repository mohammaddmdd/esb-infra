namespace Mediator.Switch.PaymentReportWithCardAuth
{
    internal class CardAuthenticateFromSwitchResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
    }
}
