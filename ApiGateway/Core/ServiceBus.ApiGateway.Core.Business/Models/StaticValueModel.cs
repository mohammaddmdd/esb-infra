using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record StaticValueModel
    {
        public string Name { get; set; }
        public string Value { get; set; }      

        public static StaticValueModel Set(StaticValue model)
        {
            if (model == null) return null;

            return new StaticValueModel
            {
                Name = model.Name,
                Value = model.Value
            };
        }
    }
}
