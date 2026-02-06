using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record ModuleApiCacheItemSmalModel
    {

        public Guid Id { get; set; }
        public string InputSelectorString { get; set; }
        public static ModuleApiCacheItemSmalModel Set(ModuleApiCacheItem model)
        {
            return new ModuleApiCacheItemSmalModel
            {
                Id = model.Id,
                InputSelectorString = model.InputSelectorString
            };
        }
    }
}