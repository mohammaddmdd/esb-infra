

namespace Mediator.Ex.Vekalati.SaleCar.Escrow.Models
{
    public class InputRequest
    {
        public string NationalCode { get; set; }

        public long? price { get; set; }

        public string DateTime { get; set; }

        public string AccountNumber { get; set; }

        public string ShebaNumber { get; set; }

        public string Mobile { get; set; }

        public int Status { get; set; }
    }
}
