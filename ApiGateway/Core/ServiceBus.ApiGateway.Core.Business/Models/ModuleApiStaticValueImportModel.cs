using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ModuleApiStaticValueImportModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public string SoapAction { get; set; }
        public string OperationId { get; set; }
        public string ApiUrl { get; set; }

    }
}
