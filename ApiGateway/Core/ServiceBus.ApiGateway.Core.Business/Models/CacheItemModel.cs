using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class EsbCacheItemModel
    {
        public EsbCacheItem EsbCacheItem { get; set; }
        public TimeSpan ExpireTime { get; set; }
        public string CacheKey { get; set; }
        public int ModuleApiId { get; set; }
        public string RequestId { get; set; }
        public string RequestBody { get; set; }
        public bool IsClientCache { get; set; }
        public static EsbCacheItemModel Set(EsbCacheItem model, TimeSpan expireTime, string cacheKey)
        {
            if (model == null)
                return null;

            return new EsbCacheItemModel
            {
                EsbCacheItem = model,
                ExpireTime = expireTime,
                CacheKey = cacheKey
            };
        }
        public static EsbCacheItemModel Create(RequestResponseModel requestResponse, TimeSpan expireTime,
                                               string cacheKey, bool isClientCache)
        {
            if (requestResponse == null)
                return null;

            return new EsbCacheItemModel
            {
                IsClientCache = isClientCache,
                ExpireTime = expireTime,
                CacheKey = cacheKey,
                ModuleApiId = requestResponse.Module.RequestModuleApi.Id,
                RequestBody = requestResponse.RequestBodyBytes.ConvertToString(),
                RequestId = requestResponse.RequestId,
                EsbCacheItem = new EsbCacheItem
                {
                    Content_Type = requestResponse.EsbResponseMessage.ContentType,
                    Headers = requestResponse.EsbResponseMessage.Headers,
                    Response = requestResponse.ResponseBody,
                    StatusCode = (HttpStatusCode)requestResponse.EsbResponseMessage.HttpStatusCode,
                    CacheDateTime = DateTime.Now
                }
            };
        }

        public static EsbCacheItemModel Set(DispatcherMessage dispatcherMessage, TimeSpan expireTime, string cacheKey)
        {
            if (dispatcherMessage == null)
                return null;

            return new EsbCacheItemModel
            {
                ExpireTime = expireTime,
                CacheKey = cacheKey,
                ModuleApiId = dispatcherMessage.RequestResponse.Module.RequestModuleApi.Id,
                RequestBody = dispatcherMessage.Body,//Bytes.ConvertToString(),
                RequestId = dispatcherMessage.RequestId,
                EsbCacheItem = new EsbCacheItem
                {
                    Content_Type = dispatcherMessage.ContentType,
                    Headers = dispatcherMessage.ResponseHeaders,
                    Response = dispatcherMessage.EndPointResponse,
                    StatusCode = dispatcherMessage.StatusCode,
                    CacheDateTime = DateTime.Now
                }
            };
        }

        public static EsbCacheItem SetModel(RequestCache model)
        {
            if (model == null)
                return null;

            return new EsbCacheItem
            {
                Content_Type = model.ContentType,
                Headers = model.ResponsHeader?.JsonDeserialize<Dictionary<string, string[]>>(),
                Response = model.ResponseBody,
                StatusCode = (HttpStatusCode)model.HttpStatusCode,
                CacheDateTime = model.CreatedAt
            };
        }
    }
}