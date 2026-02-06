using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class HeadersModel
    {
        public int Id { get; set; }
        public string OutgoingName { get; set; }
        public string IncomingName { get; set; }
        public bool IsActive { get; set; }
        public HeaderType HeaderType { get; set; }
        public int? ModuleApiId { get; set; }
        public Guid? ModuleApiStepId { get; set; }
        public Guid? MediatorId { get; set; }
        public string HeaderInput { get; set; }
        public string SoapAction { get; set; }
        public string OperationId { get; set; }
        public string Value { get; set; }
        public SystemHeaderType SystemHeaderType { get; set; }
        public string ApiUrl { get; set; }

    }
}
