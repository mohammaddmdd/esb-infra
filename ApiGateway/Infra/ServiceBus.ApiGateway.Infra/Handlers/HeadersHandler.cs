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

namespace ServiceBus.ApiGateway.Infra.Handlers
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
                requestResponse.Module.TransformHeaders?.Add(new TransformHeaderModel
                {
                    IncomingName = Constants.Header.SoapAction,
                    OutgoingName = Constants.Header.SoapAction,
                    HeaderType = HeaderType.Input
                });

            var inputTransformHeaders = requestResponse.Module.TransformHeaders?.Where(h => h.HeaderType == HeaderType.Input).Select(s => new { IncomingName = s.IncomingName.ToLower(), OutgoingName = s.OutgoingName }).Distinct().ToList();
            if (inputTransformHeaders != null && inputTransformHeaders.Any())
                foreach (var transformHeader in inputTransformHeaders)
                {
                    var keys = request.Headers
                        .Where(h => Regex.IsMatch(h.Key, $@"^({transformHeader.IncomingName.ToLower()})$", RegexOptions.Multiline))
                        .Select(h => h.Key).ToList();

                    headers.AddRange(from key in keys
                                     let incomingHeaderValue = request.Headers[key]
                                     let outgoingName = string.IsNullOrWhiteSpace(transformHeader.OutgoingName)
                                         ? key
                                         : transformHeader.OutgoingName
                                     select new KeyValuePair<string, string>(outgoingName, incomingHeaderValue));
                }

            if (requestResponse.Module.StaticHeaders != null && requestResponse.Module.StaticHeaders.Any())
                headers.AddRange(requestResponse.Module.StaticHeaders.Select(staticHeader => new KeyValuePair<string, string>(staticHeader.OutgoingName, staticHeader.Value)));

            if (requestResponse.Module.SystemHeaders != null && requestResponse.Module.SystemHeaders.Any())
                headers.AddRange(
                    from systemHeader in requestResponse.Module.SystemHeaders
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