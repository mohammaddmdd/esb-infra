using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Infra.BusinessRuleEngine.Internal;
using ServiceBus.ApiGateway.Infra.BusinessRuleEngine.Output;
using ServiceBus.ApiGateway.Infra.BusinessRuleEngine.OutPutFilter;
using ServiceBus.ApiGateway.Infra.BusinessRuleEngine.Service;
using ServiceBus.ApiGateway.Infra.Handlers.Interface;

namespace ServiceBus.ApiGateway.Infra.Handlers
{
    public class BusinessRuleEngineHandler : IBusinessRuleEngineHandler
    {
        private readonly ILogger _logger;
        private readonly IBusinessRuleEngineInternal _businessRuleEngineInternal;
        private readonly IBusinessRuleEngineService _businessRuleEngineService;
        private readonly IBusinessRuleEngineOutput _businessRuleEngineOutput;
        private readonly IBusinessRuleEngineOutPutFilter _businessRuleEngineOutPutFilter;
        private readonly IRequestHandlerSync _requestHandlerSync;
        private List<ModuleApiStepModel> _moduleApiSteps;

        public BusinessRuleEngineHandler(ILogger<BusinessRuleEngineHandler> logger,
            IBusinessRuleEngineInternal businessRuleEngineInternal,
            IBusinessRuleEngineService businessRuleEngineService,
            IBusinessRuleEngineOutput businessRuleEngineOutput,
            IBusinessRuleEngineOutPutFilter businessRuleEngineOutPutFilter,
            IRequestHandlerSync requestHandlerSync)
        {
            _logger = logger;
            _businessRuleEngineInternal = businessRuleEngineInternal;
            _businessRuleEngineService = businessRuleEngineService;
            _businessRuleEngineOutput = businessRuleEngineOutput;
            _businessRuleEngineOutPutFilter = businessRuleEngineOutPutFilter;
            _requestHandlerSync = requestHandlerSync;
        }

        public async Task<(bool IsSuccess, ResponseMessage FailedResponse)> InputProcessAsync(RequestResponseModel requestResponse, RequestContext requestContext)
        {
            if ((requestResponse.Module.RequestModuleApi.BusinessRules == null || !requestResponse.Module.RequestModuleApi.BusinessRules.Any(a => a.BusinessRuleItems.Any())) &&
                (requestResponse.SubscriptionApi?.BusinessRules == null || !requestResponse.SubscriptionApi.BusinessRules.Any(a => a.BusinessRuleItems.Any())))
                return (true, null);

            _logger.LogDebug($"start ProcBRInput");

            var stopWatch = Stopwatch.StartNew();

            _moduleApiSteps = requestResponse.Module.RequestModuleApi?.ModuleApiSteps;

            requestResponse.RequestBodyJson = requestResponse.RequestType == "Restful" ? requestResponse.RequestBodyBytes?.ConvertToString() : requestResponse.RequestBodyBytes?.ConvertToString()?.XmlStringToJsonString();
            requestResponse.ClientJson = requestResponse.Client.ToSafeJson();

            var result = await ExecuteInternalRuleAsync(requestResponse, requestContext);

            if (result.IsSuccess)
                result = await ExecuteServiceRuleAsync(requestResponse, requestContext);
        
            requestResponse.Module.RequestModuleApi.ModuleApiSteps = _moduleApiSteps;
            _moduleApiSteps = null;

            stopWatch.Stop();
            _logger.LogDebug($"End ProcBRInput totalTime:{stopWatch.ElapsedMilliseconds}ms - Res:{result.IsSuccess}");

            return result;
        }

        public async Task<(bool IsSuccess, ResponseMessage Response)> OutputProcessAsync(RequestResponseModel requestResponse, RequestContext requestContext)
        {
            if ((requestResponse.Module.RequestModuleApi.BusinessRules == null || requestResponse.Module.RequestModuleApi.BusinessRules.All(a => a.BusinessRuleOutput == null || !a.BusinessRuleOutput.Items.Any())) &&
                (requestResponse.SubscriptionApi.BusinessRules == null || requestResponse.SubscriptionApi.BusinessRules.All(a => a.BusinessRuleOutput == null || !a.BusinessRuleOutput.Items.Any())))
                return (true, null);

            _logger.LogDebug($"start ProcBROutput");

            var stopWatch = Stopwatch.StartNew();

            var result = await ExecuteOutputRuleAsync(requestResponse, requestContext);

            stopWatch.Stop();
            _logger.LogDebug($"End ProcBROutput totalTime:{stopWatch.ElapsedMilliseconds}ms - Res:{result.IsSuccess}");

            return result;
        }

        public async Task<(bool IsSuccess, ResponseMessage Response)> OutPutFilterProcessAsync(RequestResponseModel requestResponse, RequestContext requestContext)
        {
            if ((requestResponse.Module.RequestModuleApi.BusinessRules == null || !requestResponse.Module.RequestModuleApi.BusinessRules.Any(a => a.BusinessRuleItems.Any())) &&
                (requestResponse.SubscriptionApi.BusinessRules == null || !requestResponse.SubscriptionApi.BusinessRules.Any(a => a.BusinessRuleItems.Any())))
                return (true, null);

            _logger.LogDebug($"start ProcBROutPutFilter");

            var stopWatch = Stopwatch.StartNew();

            var result = await ExecuteOutPutFilterRuleAsync(requestResponse, requestContext);

            stopWatch.Stop();
            _logger.LogDebug($"End ProcBROutPutFilter totalTime:{stopWatch.ElapsedMilliseconds}ms - Res:{result.IsSuccess}");

            return result;
        }


        #region PrivateMethods

        private async Task<(bool IsSuccess, ResponseMessage FailedResponse)> ExecuteInternalRuleAsync(RequestResponseModel requestResponse, RequestContext requestContext)
        {
            (bool IsSuccess, ResponseMessage FailedResponse) result = (true, null);

            using (LogContext.PushProperty("RuleEngine", $"_BRInternal"))
            {
                _logger.LogInformation($"start ExecInternalRule");

                var stopWatch = Stopwatch.StartNew();

                var calcResult = _businessRuleEngineInternal.Calculate(requestResponse);
                if (!calcResult.IsSuccess)
                {
                    result.IsSuccess = false;
                    result.FailedResponse = calcResult.FailedResponse;
                    return result;
                }

                if (calcResult.InternalList != null)
                {

                    foreach (var internalRule in calcResult.InternalList)
                    {
                        try
                        {
                            if (string.IsNullOrEmpty(internalRule.JsonRequest))
                                throw new NullReferenceException(internalRule.Title);
                            var response = await _requestHandlerSync.HandleSync(requestResponse, internalRule, requestContext);
                            if (response.IsSuccessStatusCode) continue;
                            result.IsSuccess = false;
                            result.FailedResponse = response;
                            break;
                        }
                        catch (Exception ex)
                        {
                            switch (ex)
                            {
                                case MediatorException _:
                                    throw;
                                case NullReferenceException _:
                                    _logger.LogWarning($"internalRule jsonReqEmpty:{ex.Message}");
                                    break;
                                default:
                                    _logger.LogError(ex, $"internalRule:{ex.Message}");
                                    break;
                            }

                            result.FailedResponse = new ResponseMessage
                            {
                                HttpStatusCode = internalRule.ErrorStatusCode.GetValueOrDefault(),
                                Content = internalRule.GeneralError
                            };
                            break;
                        }
                    }
                }

                stopWatch.Stop();
                _logger.LogInformation($"End ExecInternalRule totalTime:{stopWatch.ElapsedMilliseconds}ms - Res:{result.IsSuccess}");
            }

            return result;
        }

        private async Task<(bool IsSuccess, ResponseMessage FailedResponse)> ExecuteServiceRuleAsync(RequestResponseModel requestResponse, RequestContext requestContext)
        {
            (bool IsSuccess, ResponseMessage FailedResponse) result = (true, null);

            using (LogContext.PushProperty("RuleEngine", $"_BRService"))
            {
                _logger.LogDebug($"start ExecServiceRule");

                var stopWatch = Stopwatch.StartNew();

                var calcResult = _businessRuleEngineService.Calculate(requestResponse);
                if (!calcResult.IsSuccess)
                {
                    result.IsSuccess = false;
                    result.FailedResponse = calcResult.FailedResponse;
                    return result;
                }


                if (calcResult.ServiceList != null)
                {
                    foreach (var serviceRule in calcResult.ServiceList)
                    {
                        try
                        {
                            if (string.IsNullOrEmpty(serviceRule.JsonRequest))
                                throw new NullReferenceException(serviceRule.Title);
                            var response = await _requestHandlerSync.HandleSync(requestResponse, serviceRule, requestContext);
                            if (response.IsSuccessStatusCode) continue;
                            result.IsSuccess = false;
                            result.FailedResponse = response;
                            break;
                        }
                        catch (Exception ex)
                        {
                            switch (ex)
                            {
                                case MediatorException _:
                                    throw;
                                case NullReferenceException _:
                                    _logger.LogWarning($"serviceRule jsonReqEmpty:{ex.Message}");
                                    break;
                                default:
                                    _logger.LogError(ex, $"serviceRule:{ex.Message}");
                                    break;
                            }

                            result.FailedResponse = new ResponseMessage
                            {
                                HttpStatusCode = serviceRule.ErrorStatusCode.GetValueOrDefault(),
                                Content = serviceRule.GeneralError
                            };
                            break;
                        }
                    }
                }

                stopWatch.Stop();
                _logger.LogDebug($"End ExecServiceRule totalTime:{stopWatch.ElapsedMilliseconds}ms - Res:{result.IsSuccess}");
            }

            return result;
        }

        private async Task<(bool IsSuccess, ResponseMessage Response)> ExecuteOutputRuleAsync(RequestResponseModel requestResponse, RequestContext requestContext)
        {
            (bool IsSuccess, ResponseMessage Response) result = (true, null);

            using (LogContext.PushProperty("RuleEngine", $"_BROutput"))
            {
                _logger.LogInformation($"start ExecOutputRule");

                var stopWatch = Stopwatch.StartNew();

                var outputReq = _businessRuleEngineOutput.Calculate(requestResponse);
                if (outputReq != null)
                {
                    try
                    {
                        if (string.IsNullOrEmpty(outputReq.JsonRequest))
                            throw new NullReferenceException(outputReq.Title);
                        var response = await _requestHandlerSync.HandleSync(requestResponse, outputReq,  requestContext);
                        result.IsSuccess = response.IsSuccessStatusCode;
                        result.Response = response;
                        if (result.Response.Headers == null)
                            result.Response.Headers = requestResponse.EsbResponseMessage.Headers ?? null;
                        else
                        {
                            if (requestResponse.EsbResponseMessage.Headers != null && requestResponse.EsbResponseMessage.Headers.Any())
                            {
                                foreach (var header in requestResponse.EsbResponseMessage.Headers)
                                    if (!result.Response.Headers.ContainsKey(header.Key))
                                        result.Response.Headers.Add(header.Key, header.Value);
                                    else
                                        result.Response.Headers[header.Key] = header.Value;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        switch (ex)
                        {
                            case MediatorException _:
                                throw;
                            case NullReferenceException _:
                                _logger.LogWarning($"OutputRule jsonReqEmpty:{ex.Message}");
                                break;
                            default:
                                _logger.LogError(ex, $"OutputRule:{ex.Message}");
                                break;
                        }

                        result.Response = new ResponseMessage
                        {
                            HttpStatusCode = outputReq.ErrorStatusCode.GetValueOrDefault(),
                            Content = outputReq.GeneralError
                        };
                    }
                }

                stopWatch.Stop();
                _logger.LogDebug($"End ExecOutputRule totalTime:{stopWatch.ElapsedMilliseconds}ms - Res:{result.IsSuccess}");
            }

            return result;
        }

        private async Task<(bool IsSuccess, ResponseMessage Response)> ExecuteOutPutFilterRuleAsync(RequestResponseModel requestResponse, RequestContext requestContext)
        {
            (bool IsSuccess, ResponseMessage FailedResponse) result = (true, null);

            using (LogContext.PushProperty("RuleEngine", $"_BROutPutFilter"))
            {
                var calcResult = _businessRuleEngineOutPutFilter.Calculate(requestResponse);
                if (!calcResult.IsSuccess)
                {
                    result.IsSuccess = false;
                    result.FailedResponse = calcResult.FailedResponse;
                    return result;
                }

                if (calcResult.OutPutFilterList != null)
                {
                    foreach (var outputFilterRule in calcResult.OutPutFilterList)
                    {
                        try
                        {
                            if (string.IsNullOrEmpty(outputFilterRule.JsonRequest))
                                throw new NullReferenceException(outputFilterRule.Title);
                            var response = await _requestHandlerSync.HandleSync(requestResponse, outputFilterRule,  requestContext);
                            if (response.IsSuccessStatusCode)
                            {
                                result.IsSuccess = true;
                                result.FailedResponse = response;
                                continue;
                            }
                            result.IsSuccess = false;
                            result.FailedResponse = response;
                            break;
                        }
                        catch (Exception ex)
                        {
                            switch (ex)
                            {
                                case MediatorException _:
                                    throw;
                                case NullReferenceException _:
                                    _logger.LogWarning($"outPutFilter jsonReqEmpty:{ex.Message}");
                                    break;
                                default:
                                    _logger.LogError(ex, $"outPutFilterRule:{ex.Message}");
                                    break;
                            }

                            result.FailedResponse = new ResponseMessage
                            {
                                HttpStatusCode = outputFilterRule.ErrorStatusCode.GetValueOrDefault(),
                                Content = outputFilterRule.GeneralError
                            };
                            break;
                        }
                    }
                }
            }

            return result;
        }

        #endregion

    }
}