using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ModuleApiStepPropMappingImportModel
    {
        public Guid Id { get; set; }
        public string ValuePlace { get; set; }
        public string PropName { get; set; }
        public string PropValuePaths { get; set; }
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
