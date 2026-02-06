using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.CacheTools.Models
{
    public class CacheToolModels
    {
        public record GetKeysByPatternInputModel
        {
            public string Pattern { get; set; }
            public bool IsFetchData { get; set; }
            public RedisType RedisType { get; set; }
        }

        public record KeysAndDataResult
        {
            public List<string> Keys { get; set; }
            public List<KeyWithData> KeyWithData { get; set; }
        }

        public record KeyWithData : BaseRedisInputModel
        {
            public string Key { get; set; }
            public string Value { get; set; }
            public string ProviderType { get; set; }
        }


        public record DelKeyModel
        {
            public IEnumerable<string> keys { get; set; }
            public RedisType RedisType { get; set; }
        }
    }
}
