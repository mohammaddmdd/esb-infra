
namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationOrder.Models
{
    public class OutputRequestTest
    {
        public string CustomerNumber { get; set; }
        public string NationalCode { get; set; }

        public static OutputRequestTest Create(string customerNumber, string nationalCode)
        {
            if (string.IsNullOrWhiteSpace(nationalCode) && string.IsNullOrWhiteSpace(customerNumber)) return null;
            return new OutputRequestTest
            {
                NationalCode = nationalCode,
                CustomerNumber = customerNumber
            };
        }
    }
}
