namespace Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.Models
{
    public class OutputRequest
    {
        public string CustomerNumber { get; set; }
        public string NationalCode { get; set; }
        public static OutputRequest Create(string customerNumber = "", string nationalCode = "")
        {
            if (string.IsNullOrWhiteSpace(customerNumber) && string.IsNullOrWhiteSpace(nationalCode)) return null;
            return new OutputRequest
            {
                CustomerNumber = customerNumber,
                NationalCode = nationalCode
            };
        }
    }
}
