using System;
using System.Collections.Concurrent;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ApiInputTypeDictionary
    {
        public ConcurrentDictionary<string, Type> Items { get; set; } = new ConcurrentDictionary<string, Type>();

    }
}
