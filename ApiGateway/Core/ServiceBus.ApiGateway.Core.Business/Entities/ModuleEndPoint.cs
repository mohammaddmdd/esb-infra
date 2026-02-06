using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ModuleEndPoint : Entity
    {
        public int Id { get; set; }
        public string Url { get; set; }
        public byte[] Certificate { get; set; }
        public string ContentType { get; set; }
        public ModuleEndpointSSLPolicy SSLPolicy { get; set; }
        public int ModuleId { get; set; }
        public Module Api { get; set; }
    }
}