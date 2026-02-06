using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ModuleApiStepDataMappingImportModel
    {
        public Guid Id { get; set; }
        public string MappingArea { get; set; }
        public string ContentType { get; set; }
        public string Headers { get; set; }
        public string Content { get; set; }
        public string ContentArray { get; set; }
        public HttpStatusCode? HttpStatusCode { get; set; }
        public string SoapAction { get; set; }
        public string OperationId { get; set; }
        public int Step { get; set; }
        public ApiStepOperationKind OperationKind { get; set; }
        public Guid? ParentStepId { get; set; }
        public string ApiUrl { get; set; }
        public Guid? ModuleApiStepId { get; set; }


    }
}
