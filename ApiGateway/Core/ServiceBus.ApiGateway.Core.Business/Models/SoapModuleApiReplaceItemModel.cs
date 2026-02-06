
using System;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    [Serializable]
    public record SoapModuleApiReplaceItemModel
    {
        public int Id { get; set; }
        public string ItemRoute { get; set; }
        public string ReplaceName { get; set; }
    }
}
