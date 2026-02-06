using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Business.RequestHandler
{
    public interface IModuleAction
    {
        (string moduleSection, string absolutePath) GetSectionAndPath(Uri uri);
    }

    public class SoapModuleAction : IModuleAction
    {
        public (string moduleSection, string absolutePath) GetSectionAndPath(Uri uri)
        {
            return (uri.AbsolutePath.Trim('/'), uri.AbsolutePath.Trim('/'));
        }
    }

    public class RestModuleAction : IModuleAction
    {
        public (string moduleSection, string absolutePath) GetSectionAndPath(Uri uri)
        {
            bool isAsync = false;
            string absolutePath = string.Empty;
            string moduleSection = string.Empty;
            if (uri.Segments.Length > 1)
            {
                if (uri.Segments[1].Trim('/').ToLower() == "async")
                {
                    isAsync = true;
                }

                if (!isAsync)
                {
                    moduleSection = uri.Segments[1].Trim('/');
                    absolutePath = uri.AbsolutePath.Trim('/');
                }
                else if (uri.Segments.Length > 2)
                {
                    moduleSection = uri.Segments[2].Trim('/');
                    Regex rgx = new Regex("/" + uri.Segments[1], RegexOptions.IgnoreCase);
                    absolutePath = rgx.Replace(uri.AbsolutePath, "/", 1);
                }
            }

            return (moduleSection, absolutePath.Trim('/'));
        }
    }

    public class ModuleActionFactory
    {
        public static IModuleAction Build(RequestContext context, ILogger logger)
        {
            var requestResponse = (RequestResponseModel)context.RequestResponse;

            var moduleType =
                context.Request.ContentType != null &&
                (context.Request.ContentType.Contains("xml") ||
                 context.Request.Headers.Keys.Contains("SOAPAction"))
                    ? ModuleType.Soap
                    : ModuleType.Restful;

            logger.LogWithState($"RequestType is {moduleType}" , requestResponse?.Module?.RequestModuleApi?.LogState ?? LogState.Trace);

            IModuleAction moduleAction;
            switch (moduleType)
            {
                case ModuleType.Restful:
                    moduleAction = new RestModuleAction();
                    break;
                case ModuleType.Soap:
                    moduleAction = new SoapModuleAction();
                    break;
                default:
                    moduleAction = new RestModuleAction();
                    break;
            }

            return moduleAction;
        }
    }
}