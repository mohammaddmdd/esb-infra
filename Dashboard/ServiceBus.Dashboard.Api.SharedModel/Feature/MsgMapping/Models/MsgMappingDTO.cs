using Newtonsoft.Json;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ResultMessage.Models;
using System;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.MsgMapping.Models
{
    public class MsgMappingDtO
    {
        public string SourceName { get; set; }
        public string SourceRsCode { get; set; }
        public string FaMessage { get; set; }
        public string EnMessage { get; set; }
        public string Title { get; set; }
        public int IPGRsCode { get; set; }
    }
}