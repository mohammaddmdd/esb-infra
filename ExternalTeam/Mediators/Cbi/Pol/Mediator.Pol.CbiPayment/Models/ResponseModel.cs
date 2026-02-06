
namespace Mediator.Pol.CbiPayment.Models
{
    public class Response
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public string GregorianDate { get; set; }
        public string SolarDate { get; set; }
    }
}
