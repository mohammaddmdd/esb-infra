using ServiceBus.ApiGateway.BTM.Persistense.EF._2_Migrations;
using ServiceBus.ApiGateway.Core.Business.Enums;


namespace ServiceBus.Dashboard.Api.SharedModel.Feature.EndPoints.Models
{
    public class EndpointDTO
    {
        public Guid Guid { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ThumbPrint { get; set; }
        public CommunicationType CommunicationType { get; set; }
        public bool IncludeCertificate { get; set; }
        public string CertificatePassword { get; set; }
        public string QueueUsername { get; set; }
        public string QueuePassword { get; set; }
    }
}