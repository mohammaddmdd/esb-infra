using System;
using System.Collections.Generic;
using System.Text;

namespace BTM.Domain.EndpointRequestLogs
{
    public class EndpointRequestLog
    {
        public Guid Id { get; set; }
        public DateTime? ResponseDateTime { get; set; }
        public string RequestBody { get; set; }
        public string ResponseBody { get; set; }
        public Nullable<int> ModuleApiId { get; set; }
        public string EsbRequestZone { get; set; }
        public string ExecutorZone { get; set; }
        public string RequestId { get; set; }
        public Nullable<int> HttpStatusCode { get; set; }
        public Nullable<int> ClientId { get; set; }
        public Guid? StepId { get; set; }
        public Nullable<int> StepIndex { get; set; }
        public string ModuleSection { get; set; }
        public string OperationId { get; set; }
        public Guid? EndPointId { get; set; }
        public string EndPointUrl { get; set; }
        public DateTime? InsertedDateTime { get; set; }
    }
}
