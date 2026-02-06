using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ExtraInfo
    {
        public string MediatorName { get; set; }
        public int ModuleId { get; set; }
        public int ModuleApiId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleApiName { get; set; }
        public string Zone { get; set; }
        public string RequestAddress { get; set; }
        public int MediatorIndex { get; set; }
        public string EndPointUri { get; set;}

    }
}
