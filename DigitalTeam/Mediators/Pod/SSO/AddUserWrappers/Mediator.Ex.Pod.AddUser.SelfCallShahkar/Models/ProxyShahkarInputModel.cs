namespace Mediator.Ex.Pod.AddUser.SelfCallShahkar.Models
{
    public class ProxyShahkarInputModel
    {
        public string RequestId { get; set; }

        public string ServiceNumber { get; set; }

        public int ServiceType { get; set; }

        public int IdentificationType { get; set; }

        public string IdentificationNo { get; set; }

        public string Value1 { get; set; }

        public string Value2 { get; set; }

        public string Value3 { get; set; }

        public string Value4 { get; set; }

        public string Value5 { get; set; }

        public string Value6 { get; set; }

        public static ProxyShahkarInputModel Create(InputRequestModel inputRequestModel, int identificationType, int serviceType)
        {
            return new ProxyShahkarInputModel
            {
                IdentificationNo = inputRequestModel?.NationalCode,
                ServiceNumber = inputRequestModel?.PhoneNumber,
                IdentificationType = identificationType,
                ServiceType = serviceType
            };
        }
    }
}