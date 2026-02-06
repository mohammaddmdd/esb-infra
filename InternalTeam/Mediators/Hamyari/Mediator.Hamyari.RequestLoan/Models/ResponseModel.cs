
namespace Mediator.Hamyari.RequestLoan.Models
{
    public class ResponseModel
    {
        public string RequestVersion { get; set; }
        public string SerialNumber { get; set; }
        public object ModelStateErrors { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }
}
