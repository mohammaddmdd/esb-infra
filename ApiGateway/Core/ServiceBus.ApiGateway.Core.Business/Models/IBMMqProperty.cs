using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class IBMMqProperty
    {
        public IBMMqPropertyType Type { get; set; }
        public string Name { get; set; }
        public object Value { get; set; }
    }
}
