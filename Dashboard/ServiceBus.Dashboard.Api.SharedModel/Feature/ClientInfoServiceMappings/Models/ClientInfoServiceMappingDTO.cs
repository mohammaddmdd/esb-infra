using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.Dashboard.Feature.ClientInfoServiceMappings.Models
{
    
    public class ClientInfoServiceMappingDTO
    {
        public int Id { get; set; }
        public string EsbApiId { get; set; }
        public string ClientInfoServiceId { get; set; }
        public string ModuleName { get; set; }
        public string ApiName { get; set; }
        public string OperationId { get; set; }

    }
}