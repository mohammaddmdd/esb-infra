using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{

    public class TransformHeader : Header
    {
        public string IncomingName { get; set; }
        public HeaderType HeaderType { get; set; }
    }
}