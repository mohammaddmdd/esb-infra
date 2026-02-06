using Simulator.Shared.Enums;
using Simulator.Shared.Models.EntityModels;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using HttpMethod = Simulator.Shared.Enums.HttpMethod;

namespace Simulator.Shared.Models.CacheModels
{
    public class CacheModuleApi
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Path { get; set; }
        public string ContentType { get; set; }
        public HttpMethod HttpMethod { get; set; }
        public string SoapAction { get; set; }
        public HttpStatusCode SuccessHttpStatusCode { get; set; }
        public HttpStatusCode FailedHttpStatusCode { get; set; }
        public string SuccessBody { get; set; }
        public string FailedBody { get; set; }
        public string SuccessHeaders { get; set; }
        public string FailedHeaders { get; set; }
        public int? TimeOut { get; set; }
        public State State { get; set; }
        public long ModuleId { get; set; }
        public ExecuteMode ExecuteMode { get; set; }
        public string UniqueIdentifier { get; set; }
        public virtual List<CacheScenario> Scenarios { get; set; }
    }
}
