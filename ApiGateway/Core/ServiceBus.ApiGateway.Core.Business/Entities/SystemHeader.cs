using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{

    public class SystemHeader  : Header
    {

        public SystemHeaderType SystemHeaderType { get; set; }
    }
}