using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.HealthChecks
{
    public static class HealthChecksExtention
    {
        public static Task WriteResponse(HttpContext httpContext, HealthReport result)
        {
            httpContext.Response.ContentType = "application/json";
            //var json = new JObject(
            //    new JProperty("status", result.Status.ToString()),
            //    new JProperty("results", new JObject(result.Entries.Select(pair =>
            //        new JProperty(pair.Key, new JObject(
            //            new JProperty("status", pair.Value.Status.ToString()),
            //            new JProperty("description", pair.Value.Description),
            //            new JProperty("exception", pair.Value.Exception?.Message),
            //            new JProperty("data", new JObject(pair.Value.Data.Select(p => new JProperty(p.Key, p.Value))))))))));
            //return httpContext.Response.WriteAsync(json.ToString(Formatting.Indented));

            var json = JsonConvert.SerializeObject(result);
            return httpContext.Response.WriteAsync(json);
        }

        public static TValue GetValueOrDefault<TKey, TValue>
            (this IDictionary<TKey, TValue> dictionary, TKey key)
        {
            TValue value;
            var result = dictionary.TryGetValue(key, out value) ? value : default;
            if ((result == null) && (typeof(TValue) == typeof(string)))
                result = (TValue)Convert.ChangeType(string.Empty, typeof(TValue));

            return result;
        }
    }
}
