using ServiceBus.Dashboard.Api.SharedModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models
{
    public class ApiCacheItemDTO
    {
        public Guid Guid { get; set; }
        public int ModuleApiId { get; set; }
        public string InputSelectorString { get; set; }
        public IEnumerable<AssemblyBasicInfoModel> Inputs { get; set; }
    }
}