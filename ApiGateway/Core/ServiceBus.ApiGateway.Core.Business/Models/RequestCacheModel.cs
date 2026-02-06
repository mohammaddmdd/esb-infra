using Dapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class RequestCacheModel
    {
        public int ModuleApiId { get; set; }
        public string ResponseBody { get; set; }
        public string RequestId { get; set; }
        public Nullable<int> HttpStatusCode { get; set; }
        public string RequestBody { get; set; }
        public DateTime ExpireDateTime { get; set; }
        public static RequestCache Create(EsbCacheItemModel model)
        {
            if (model == null)
                return null;

            DateTime dateTime = DateTime.Now;
            dateTime = dateTime + model.ExpireTime;

            return new RequestCache
            {
                ExpireDateTime = dateTime,
                HttpStatusCode = (int)model.EsbCacheItem.StatusCode,
                ModuleApiId = model.ModuleApiId,
                RequestBody = model.RequestBody,
                ResponseBody = model.EsbCacheItem.Response,
                RequestId = model.RequestId,
                CacheKey = model.CacheKey,
                ContentType = model.EsbCacheItem.Content_Type,
                ResponsHeader = model.EsbCacheItem?.Headers?.ToJson()
            };
        }

        public static List<DynamicParameters> Create(List<EsbCacheItemModel> model)
        {
            if (model.Count == 0)
                return null;

            var requestCaches = new List<DynamicParameters>();

            foreach (var item in model)
            {
                if (item?.EsbCacheItem?.Headers != null && item.EsbCacheItem.Headers.ContainsKey("FromCache"))
                    item.EsbCacheItem?.Headers?.Remove("FromCache");

                var log = new DynamicParameters();
                log.Add("ExpireDateTime", DateTime.Now + item.ExpireTime, DbType.DateTime);
                log.Add("HttpStatusCode", (int)item.EsbCacheItem.StatusCode, DbType.Int32);
                log.Add("ModuleApiId", item.ModuleApiId, DbType.Int32);
                log.Add("RequestBody", item.RequestBody, DbType.String);
                log.Add("ResponseBody", item.EsbCacheItem.Response, DbType.String);
                log.Add("RequestId", item.RequestId, DbType.String);
                log.Add("CacheKey", item.CacheKey, DbType.String);
                log.Add("ContentType", item.EsbCacheItem.Content_Type, DbType.String);
                log.Add("ResponsHeader", item.EsbCacheItem?.Headers?.ToJson(), DbType.String);
                log.Add("IsClientCache", item.IsClientCache, DbType.Boolean);

                requestCaches.Add(log);
            }

            return requestCaches;
        }

        public static List<DynamicParameters> Create(RequestResponseModel requestResponseModel)
        {
            if (requestResponseModel.EsbCacheItemModel.Count == 0)
                return null;

            var requestCaches = new List<DynamicParameters>();

            foreach (var item in requestResponseModel.EsbCacheItemModel)
            {
                if (item?.EsbCacheItem?.Headers != null && item.EsbCacheItem.Headers.ContainsKey("FromCache"))
                    item.EsbCacheItem?.Headers?.Remove("FromCache");

                var log = new DynamicParameters();
                log.Add("ExpireDateTime", DateTime.Now + item.ExpireTime, DbType.DateTime);
                log.Add("HttpStatusCode", (int)item.EsbCacheItem.StatusCode, DbType.Int32);
                log.Add("ModuleApiId", item.ModuleApiId != 0 ? item.ModuleApiId : requestResponseModel.Module?.RequestModuleApi?.Id, DbType.Int32);
                log.Add("RequestBody", item.RequestBody, DbType.String);
                log.Add("ResponseBody", item.EsbCacheItem.Response, DbType.String);
                log.Add("RequestId", item.RequestId ?? requestResponseModel.RequestId, DbType.String);
                log.Add("CacheKey", item.CacheKey, DbType.String);
                log.Add("ContentType", item.EsbCacheItem.Content_Type, DbType.String);
                log.Add("ResponsHeader", item.EsbCacheItem?.Headers?.ToJson(), DbType.String);
                log.Add("IsClientCache", item.IsClientCache, DbType.Boolean);

                requestCaches.Add(log);
            }

            return requestCaches;
        }

    }
}
