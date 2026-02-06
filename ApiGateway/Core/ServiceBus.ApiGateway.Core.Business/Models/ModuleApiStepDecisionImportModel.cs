using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ModuleApiStepDecisionImportModel
    {
        public Guid Id { get; set; }
        public int Index { get; set; }
        public string Kind { get; set; }
        public string Parameter { get; set; }
        public string ParamType { get; set; }
        public string Condition { get; set; }
        public string Value { get; set; }
        public int? GotoIndex { get; set; }
        public string Response { get; set; }
        public HttpStatusCode HttpStatusCode { get; set; }
        public string ContentType { get; set; }
        public string SoapAction { get; set; }
        public string OperationId { get; set; }
        public int Step { get; set; }
        public ApiStepOperationKind OperationKind { get; set; }
        public Guid? ParentStepId { get; set; }


        public string ApiUrl { get; set; }

        public Guid? ModuleApiStepId { get; set; }


    }
}
