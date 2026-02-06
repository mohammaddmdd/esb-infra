using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ActiveMqProperty
    {
        public ActiveMqPropertyType Type { get; set; }
        public string Name { get; set; }
        public object Value { get; set; }
    }
}
