using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ModuleApiPropImportModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string DefaultValue { get; set; }
        public string SoapAction { get; set; }
        public string OperationId { get; set; }
        public string ApiUrl { get; set; }

    }

}
