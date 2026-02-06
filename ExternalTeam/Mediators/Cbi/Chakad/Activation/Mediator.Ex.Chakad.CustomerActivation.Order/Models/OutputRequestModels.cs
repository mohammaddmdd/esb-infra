namespace Mediator.Ex.Chakad.CustomerActivation.Order.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }
        public static OutputRequest Create(string nationalCode)
        {
            return new OutputRequest
            {
                NationalCode = nationalCode
            };
        }
    }
}
