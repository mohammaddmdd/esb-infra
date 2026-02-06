namespace Mediator.Hamyari.ChangeLoanRequestStatus.Models
{
    public class ErrorResponse
    {
        public string Message { get; set; }
        public int ErrorCode { get; set; }
        public Dictionary<string, string[]> ModelStateErrors { get; set; }
    }
}
