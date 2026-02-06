using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Simulator.Models;
using Options = Simulator.Models.Options;

namespace Simulator.Middlewares
{
    public class RoutingMiddleware
    {
        public RoutingMiddleware(RequestDelegate next)
        {
        }

        private string CalcConditions(IEnumerable<Condition> conditions, IHeaderDictionary headers, string contents, string queryString)
        {
            var conditionString = "(";
            foreach (var condition in conditions)
            {
                if (condition.Conditions != null && condition.Conditions.Any())
                    conditionString += CalcConditions(condition.Conditions, headers, contents, queryString);
                else if (!string.IsNullOrWhiteSpace(condition.Operator))
                    conditionString += " " + condition.Operator + " ";
                else
                    conditionString += $" {(condition.ComparisonMethod.StartsWith('!') ? !ComputeCondition(condition, headers, contents, queryString) : ComputeCondition(condition, headers, contents, queryString))} ";
            }

            return conditionString + ")";
        }

        private bool ComputeCondition(Condition condition, IHeaderDictionary headers, string contents, string queryString)
        {
            if (condition.Place == "Header")
            {
                if (string.IsNullOrWhiteSpace(condition.HeaderName) ||
                    string.IsNullOrWhiteSpace(condition.Value))
                    return true;

                if (!headers.Any() ||
                    !headers.ContainsKey(condition.HeaderName))
                    return false;

                var headVal = headers[condition.HeaderName][0];
                if (condition.ComparisonMethod.Contains("Contains"))
                    return headVal.Contains(condition.Value);

                return headVal == condition.Value;
            }

            if (condition.Place == "QueryString")
            {
                if (string.IsNullOrWhiteSpace(condition.Value))
                    return false;

                if (condition.ComparisonMethod.Contains("Contains"))
                    return queryString.Contains(condition.Value.RemoveExtraCharacter());

                return queryString == condition.Value.RemoveExtraCharacter();
            }

            if (string.IsNullOrWhiteSpace(condition.Value))
                return false;

            if (condition.ComparisonMethod.Contains("Contains"))
                return contents.Contains(condition.Value.RemoveExtraCharacter());

            return contents == condition.Value.RemoveExtraCharacter();
        }

        public async Task Invoke(HttpContext httpContext, IOptionsSnapshot<Options> options)
        {
            try
            {
                var path = httpContext.Request.Path;
                var selectedOptions = options.Value.Services.Where(a => a.RequestedPath == path);

                var services = selectedOptions as Service[] ?? selectedOptions.ToArray();
                if (!services.Any())
                {
                    httpContext.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    httpContext.Response.ContentType = "application/json";
                    await httpContext.Response.WriteAsync("Service is not simulated");
                    return;
                }

                string rawData;
                string queryString = "";
                using (var reder = new StreamReader(httpContext.Request.Body, Encoding.UTF8))
                {
                    if (httpContext.Request.QueryString.HasValue && !string.IsNullOrWhiteSpace(httpContext.Request.QueryString.Value))
                        queryString = httpContext.Request.QueryString.Value;
                    //else
                    //{
                    rawData = (await reder.ReadToEndAsync())
                        .RemoveExtraCharacter();

                    if (httpContext.Request.ContentType == "application/x-www-form-urlencoded")
                        rawData = HttpUtility.UrlDecode(rawData).RemoveExtraCharacter();
                    //}
                }

                if (!string.IsNullOrWhiteSpace(services.First().RequestSoapAction))
                {
                    var soapAction = httpContext
                        .FillSoapActionHeaderIfEmpty(Encoding.UTF8.GetBytes(rawData));

                    services = services
                        .Where(a => a.RequestSoapAction == soapAction).ToArray();
                }

                var dt = new DataTable();
                foreach (var item in services)
                {
                    var conditionsString = CalcConditions(item.Conditions, httpContext.Request.Headers, rawData, queryString);

                    var res = (bool)dt.Compute(conditionsString, "");
                    if (!res) continue;

                    await SetOutPut(httpContext, item);
                    return;
                }

                httpContext.Response.StatusCode = (int)HttpStatusCode.NotFound;
                httpContext.Response.ContentType = "application/json";
                await httpContext.Response.WriteAsync("Input not simulated");
            }
            catch (Exception ex)
            {
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                httpContext.Response.ContentType = "application/json";
                await httpContext.Response.WriteAsync(ex.Message);
            }
        }

        private static async Task SetOutPut(HttpContext httpContext, Service service)
        {
            httpContext.Response.ContentType = service.ContentType;
            httpContext.Response.StatusCode = (int)service.HttpStatusCode;
            if (service.HttpStatusCode == HttpStatusCode.RequestTimeout)
                await Task.Delay(300000);

            service.ResponseBody = service.ResponseBody
                .ReplaceDatetimePersian()
                .ReplaceDatetime()
                .ReplaceGuid()
                .ReplaceAddedDatetimePersian()
                .ReplaceAddedDatetime()
                .ReplaceGuid()
                .ReplaceRandomInt()
                .ReplaceRandomString()
                .ReplaceUniqueInt()
                .ReplaceUniquelong();

            foreach (var item in service.ResponseHeaders)
            {
                var value = item.Value
                    .ReplaceDatetimePersian()
                    .ReplaceDatetime()
                    .ReplaceGuid()
                    .ReplaceAddedDatetimePersian()
                    .ReplaceAddedDatetime()
                    .ReplaceGuid()
                    .ReplaceRandomInt()
                    .ReplaceRandomString()
                    .ReplaceUniqueInt()
                    .ReplaceUniquelong();

                if (httpContext.Response.Headers.ContainsKey(item.Key))
                    httpContext.Response.Headers[item.Key] = value;
                else
                    httpContext.Response.Headers.Add(item.Key, value);
            }

            await httpContext.Response.WriteAsync(service.ResponseBody);
        }


    }

    public static class RoutingMiddlewareExtension
    {
        public static IApplicationBuilder UseRoutingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RoutingMiddleware>();
        }
    }
}
