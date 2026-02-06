namespace Mediator.In.Hamyari.RejectRequestLegalCustomer.Models
{
    public class ErrorResponseModel
    {
        public ModelStateError ModelStateErrors { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }

    public class ModelStateError
    {
        public List<string> SerialNumber { get; set; }
        public List<string> RequestVersion { get; set; }
    }
}
