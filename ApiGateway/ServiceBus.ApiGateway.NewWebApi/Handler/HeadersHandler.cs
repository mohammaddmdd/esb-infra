using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Headers;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.Handlers.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;

namespace ServiceBus.ApiGateway.NewWebApi.Handler
{
    public class HeadersHandler : IHeadersHandler
    {
        private readonly ILogger _logger;
        private readonly ISystemHeaderResolverFactory _systemHeaderResolverFactory;

        public HeadersHandler(ILogger<HeadersHandler> logger, ISystemHeaderResolverFactory systemHeaderResolverFactory)
        {
            _logger = logger;
            _systemHeaderResolverFactory = systemHeaderResolverFactory;
        }

        public Dictionary<string, string[]> ComputeRequestHeaders(RequestResponseModel requestResponse, RequestContext requestContext)
        {
            var headers = new List<KeyValuePair<string, string>>();
            var request = requestContext.Request;
            if (requestResponse.Module.ModuleType == ModuleType.Soap)
                requestResponse.Module.TransformHeaders?.Add(TransformHeaderModel.SetInput(Constants.Header.SoapAction, HeaderType.Input));

            var inputTransformApistepHeaders = requestResponse.Module.RequestModuleApi.ModuleApiSteps.SelectMany(s => s.TransformHeaders?.Where(h => h.HeaderType == HeaderType.Input)).ToList();
            if (inputTransformApistepHeaders != null && inputTransformApistepHeaders.Any())
            {
                foreach (var transformHeader in inputTransformApistepHeaders)
                {
                    if (headers.Any(s => s.Key == transformHeader.OutgoingName))
                        continue;

                    var keys = request.Headers
                       .Where(h => h.Key.ToLowerInvariant() == transformHeader.IncomingName.ToLowerInvariant())
                        .Select(h => h.Key).ToList();

                    headers.AddRange(from key in keys
                                     let incomingHeaderValue = request.Headers[key]
                                     let outgoingName = string.IsNullOrWhiteSpace(transformHeader.OutgoingName)
                                         ? key
                                         : transformHeader.OutgoingName
                                     select new KeyValuePair<string, string>(outgoingName, incomingHeaderValue));
                }
            }

            var inputTransformApiHeaders = requestResponse.Module.RequestModuleApi.TransformHeaders?.Where(h => h.HeaderType == HeaderType.Input).ToList();
            if (inputTransformApiHeaders != null && inputTransformApiHeaders.Any())
            {
                foreach (var transformHeader in inputTransformApiHeaders)
                {
                    if (headers.Any(s => s.Key == transformHeader.OutgoingName))
                        continue;

                    var keys = request.Headers
                       .Where(h => h.Key.ToLowerInvariant() == transformHeader.IncomingName.ToLowerInvariant())
                        .Select(h => h.Key).ToList();

                    headers.AddRange(from key in keys
                                     let incomingHeaderValue = request.Headers[key]
                                     let outgoingName = string.IsNullOrWhiteSpace(transformHeader.OutgoingName)
                                         ? key
                                         : transformHeader.OutgoingName
                                     select new KeyValuePair<string, string>(outgoingName, incomingHeaderValue));
                }
            }

            var inputTransformHeaders = requestResponse.Module.TransformHeaders?.Where(h => h.HeaderType == HeaderType.Input).ToList();
            if (inputTransformHeaders != null && inputTransformHeaders.Any())
            {
                foreach (var transformHeader in inputTransformHeaders)
                {
                    if (headers.Any(s => s.Key == transformHeader.OutgoingName))
                        continue;

                    var keys = request.Headers
                       .Where(h => h.Key.ToLowerInvariant() == transformHeader.IncomingName.ToLowerInvariant())
                        .Select(h => h.Key).ToList();

                    headers.AddRange(from key in keys
                                     let incomingHeaderValue = request.Headers[key]
                                     let outgoingName = string.IsNullOrWhiteSpace(transformHeader.OutgoingName)
                                         ? key
                                         : transformHeader.OutgoingName
                                     select new KeyValuePair<string, string>(outgoingName, incomingHeaderValue));
                }
            }


            if (requestResponse.Module.RequestModuleApi.ModuleApiSteps.SelectMany(s => s.StaticHeaders) != null && requestResponse.Module.RequestModuleApi.ModuleApiSteps.SelectMany(s => s.StaticHeaders).Any())
                headers.AddRange(requestResponse.Module.RequestModuleApi.ModuleApiSteps
                    .SelectMany(s => s.StaticHeaders
                    .Where(a => headers.All(b => !string.Equals(b.Key, a.OutgoingName, StringComparison.CurrentCultureIgnoreCase)))
                    .Select(staticHeader => new KeyValuePair<string, string>(staticHeader.OutgoingName, staticHeader.Value))));

            if (requestResponse.Module.RequestModuleApi.StaticHeaders != null && requestResponse.Module.RequestModuleApi.StaticHeaders.Any())
                headers.AddRange(requestResponse.Module.RequestModuleApi.StaticHeaders
                    .Where(a => headers.All(b => !string.Equals(b.Key, a.OutgoingName, StringComparison.CurrentCultureIgnoreCase)))
                    .Select(staticHeader => new KeyValuePair<string, string>(staticHeader.OutgoingName, staticHeader.Value)));

            if (requestResponse.Module.StaticHeaders != null && requestResponse.Module.StaticHeaders.Any())
                headers.AddRange(requestResponse.Module.StaticHeaders
                    .Where(a => headers.All(b => !string.Equals(b.Key, a.OutgoingName, StringComparison.CurrentCultureIgnoreCase)))
                    .Select(staticHeader => new KeyValuePair<string, string>(staticHeader.OutgoingName, staticHeader.Value)));


            if (requestResponse.Module.RequestModuleApi.ModuleApiSteps.SelectMany(s => s.SystemHeaders) != null && requestResponse.Module.RequestModuleApi.ModuleApiSteps.SelectMany(s => s.SystemHeaders).Any())
                headers.AddRange(
                    from systemHeader in requestResponse.Module.RequestModuleApi.ModuleApiSteps.SelectMany(s => s.SystemHeaders).Where(a => headers.All(b => !string.Equals(b.Key, a.OutgoingName, StringComparison.CurrentCultureIgnoreCase)))
                    let resolver = _systemHeaderResolverFactory.GetResolver(systemHeader.SystemHeaderType)
                    let headerValue = resolver?.GetHeaderValue(requestContext)
                    where headerValue != null && headers.Any(s => s.Key != systemHeader.OutgoingName)
                    select new KeyValuePair<string, string>(systemHeader.OutgoingName, headerValue));

            if (requestResponse.Module.RequestModuleApi.SystemHeaders != null && requestResponse.Module.RequestModuleApi.SystemHeaders.Any())
                headers.AddRange(
                    from systemHeader in requestResponse.Module.RequestModuleApi.SystemHeaders.Where(a => headers.All(b => !string.Equals(b.Key, a.OutgoingName, StringComparison.CurrentCultureIgnoreCase)))
                    let resolver = _systemHeaderResolverFactory.GetResolver(systemHeader.SystemHeaderType)
                    let headerValue = resolver?.GetHeaderValue(requestContext)
                    where headerValue != null && headers.Any(s => s.Key != systemHeader.OutgoingName)
                    select new KeyValuePair<string, string>(systemHeader.OutgoingName, headerValue));

            if (requestResponse.Module.SystemHeaders != null && requestResponse.Module.SystemHeaders.Any())
                headers.AddRange(
                    from systemHeader in requestResponse.Module.SystemHeaders.Where(a => headers.All(b => !string.Equals(b.Key, a.OutgoingName, StringComparison.CurrentCultureIgnoreCase)))
                    let resolver = _systemHeaderResolverFactory.GetResolver(systemHeader.SystemHeaderType)
                    let headerValue = resolver?.GetHeaderValue(requestContext)
                    where headerValue != null
                    select new KeyValuePair<string, string>(systemHeader.OutgoingName, headerValue));

            return headers
                .GroupBy(header => header.Key, header => header.Value)
                .ToDictionary(group => group.Key, group => group.ToArray());
        }
    }
}
