using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Command
{
    public class UpdateApiCacheItemCommand : CreateApiCacheItemCommand
    {
        public Guid Guid { get; set; }
    }
}