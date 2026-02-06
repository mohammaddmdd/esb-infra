using Microsoft.Extensions.Localization;
using NSwag;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class RestApiHelper : IRestApiHelper
    {
        private readonly IStringLocalizer _localizer;

        public RestApiHelper(IStringLocalizer<ServicesResource> localizer)
        {
            _localizer = localizer;
        }
        public async Task<List<ModuleApiImportModel>> GetApisAsync(string swaggerJson)
        {
            try
            {
                var document = await OpenApiDocument.FromJsonAsync(swaggerJson);

                List<ModuleApiImportModel> actions = new List<ModuleApiImportModel>();
                foreach (var operations in document?.Operations?.ToList())
                {
                    actions.Add(new ModuleApiImportModel
                    {
                        Method = ConvertMethod(operations.Method),
                        Name = operations.Operation.Summary ?? operations.Operation.OperationId ?? operations.Operation.Tags?[0] + "_" + operations.Method.ToString(),
                        Path = operations.Path,
                        OperationId = operations.Operation.OperationId ?? operations.Operation.Tags?[0] + "_" + operations.Method.ToString()
                    });
                }

                return actions;
            }
            catch (Newtonsoft.Json.JsonReaderException exception)
            {
                throw new InvalidModelStateException(exception.Message, "file", _localizer["UploadFileIsNotValid"]);
            }
        }

        private HttpMethodType ConvertMethod(string method)
        {
            switch (method)
            {
                case "get":
                    return HttpMethodType.Get;
                case "post":
                    return HttpMethodType.Post;
                case "put":
                    return HttpMethodType.Put;
                case "delete":
                    return HttpMethodType.Delete;
                case "options":
                    return HttpMethodType.Options;
                case "head":
                    return HttpMethodType.Head;
                case "patch":
                    return HttpMethodType.Patch;
                case "trace":
                    return HttpMethodType.Trace;
                default:
                    throw ServiceBusClientException.InvalidSwaggerHttpMethod(method.ToString());
            }
        }
    }
}