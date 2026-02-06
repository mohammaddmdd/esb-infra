using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Proxy.Shahkar.Models
{
    public class OutputRequest
    {
        public string IdentificationType { get; set; }

        public string IdentificationNo { get; set; }

        public string ServiceType { get; set; }

        public string ServiceNumber { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequest
            {

                IdentificationType = inputRequest.IdentificationType.ToSafeString(),
                ServiceType = inputRequest.ServiceType.ToSafeString(),
                IdentificationNo = inputRequest.IdentificationNo,
                ServiceNumber = inputRequest.ServiceNumber,

            };
        }
    }
}
