using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Feature.Clients.Models;
using ServiceBus.Exceptions;
using Spring.Validation;
using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models
{
    
    public class ModuleApiStepClientDTO
    {
        public Guid ModuleApiStepId { get; set; }
        public int ClientId { get; set; }
        public ClientDTO Client { get; set; }


    }
}