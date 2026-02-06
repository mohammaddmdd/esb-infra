namespace Mediator.Dgt.Pod.CorePlatform.GetCustomerSignature.Business.Models
{
    public class OutputRequest
    {

        public string CustomerNumber { get; set; }

        public static OutputRequest Create(string customerNumber)
        {
            if (string.IsNullOrWhiteSpace(customerNumber) == null)
                return null;

            return new OutputRequest()
            {
                CustomerNumber = customerNumber
            };
        }

    }
}
