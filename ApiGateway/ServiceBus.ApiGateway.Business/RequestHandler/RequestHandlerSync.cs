using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Interface;
using ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.RunningStrategies;
using ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.ReverseSterategies;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Business.Helper;
using ServiceBus.ApiGateway.Core.Infra.TransactionStorageTemporary;

namespace ServiceBus.ApiGateway.Business.RequestHandler
{
    public class RequestHandlerSync : IRequestHandlerSync
    {
        #region properties & constructors
        private readonly ILogger _logger;
        private readonly IDispatcher _dispatcher;
        private readonly IRequestManager _requestManager;
        private readonly IExceptionHandlerFactory _exceptionServiceHandlers;
        private readonly GroupPipelineHandler _groupCallHandler;
        private readonly TransactionStorageTemporaryManager transactionStorageTemporaryManager;

        public RequestHandlerSync(
            ILogger<RequestHandlerSync> logger,
            IDispatcher dispatcher,
            IRequestManager requestManager,
            IExceptionHandlerFactory exceptionServiceHandlers,
            GroupPipelineHandler groupCallHandler,
            TransactionStorageTemporaryManager transactionStorageTemporaryManager
            )
        {
            _groupCallHandler = groupCallHandler;
            this.transactionStorageTemporaryManager = transactionStorageTemporaryManager;
            _exceptionServiceHandlers = exceptionServiceHandlers;
            _logger = logger;
            _dispatcher = dispatcher;
            _requestManager = requestManager;
        }
        #endregion

        public async Task<ResponseMessage> HandleSync(RequestResponseModel requestResponse, RuleEngineModel ruleEngineModel,RequestContext requestContext)
        {
            var responseMessage = new ResponseMessage();
            try
            {
                responseMessage = await _dispatcher.SendRequestToEndpointAsync(new DispatcherMessage(requestResponse, _requestManager, ruleEngineModel, transactionStorageTemporaryManager,requestContext));
                //requestResponse.EsbResponseTimes = responseMessage.SmallReqResModel.EsbResponseTimes;
                //requestResponse.ProxyResponseTimes = responseMessage.SmallReqResModel.ProxyResponseTimes;
                //requestResponse.OutComingHttpResponseBody = responseMessage.SmallReqResModel.OutcomingHttpResponseBody;
            }
            catch (Exception ex)
            {
                requestResponse.EsbResponseTimes = ex.Data["EsbResponseTimes"]?.ToString();
                requestResponse.ProxyResponseTimes = ex.Data["ProxyResponseTimes"]?.ToString();

                Message message = null;
                switch (ex)
                {
                    case ServiceBusServerException serverEx:
                        {
                            message = await _requestManager.GetResultMessageByTitle(serverEx.ExceptionMessage.UserMessageName);
                            break;
                        }
                    case ServiceBusClientException clientEx:
                        {
                            message = await _requestManager.GetResultMessageByTitle(clientEx.ExceptionMessage.UserMessageName);
                            break;
                        }
                    case MediatorException _: throw;
                }

                _logger.LogError(ex, $"{ex.Message} BrHandlerAsync:{message?.FaMessage}");

                var statusCode = ex.Data["HttpStatusCode"].ToString().ToSafeInt();
                responseMessage.Content = message != null && requestResponse.ContentType.ToLower().Contains("json") ? new { IsSuccess = false, Message = message.FaMessage, message.RsCode }.ToJson() : ruleEngineModel.GeneralError;
                responseMessage.ContentType = requestResponse.ContentType;
                responseMessage.HttpStatusCode = statusCode != 0 ? statusCode : ruleEngineModel.ErrorStatusCode.GetValueOrDefault();
            }

            return responseMessage;
        }

        //public async Task HandleSync(RedirectContext redirectContext)
        //{
        //    //    _logger?.HttpRequestHandlerSendDispatcherMessage();

        //    //    var toProcess = new ToProcess
        //    //    {
        //    //        Counter = 0,
        //    //        GlobalExtra = new List<Dictionary<string, object>>(),
        //    //        ModuleApi = redirectContext.RequestResponse.Module.RequestModuleApi,
        //    //        RedirectContext = redirectContext,
        //    //        RequestBody = redirectContext.RequestResponse.RequestBodyBytes.ConvertToString(),

        //    //        TransactionReverser = ReverseSterategyFactory.Create(redirectContext.RequestResponse.Module.RequestModuleApi),
        //    //        RequestManager = _requestManager,
        //    //        ExceptionServiceHandlers = _exceptionServiceHandlers,
        //    //        Logger = _logger,
        //    //        Dispatcher = _dispatcher
        //    //    };


        //    //    toProcess.Logger?.HttpRequestHandlerSendDispatcherMessage();
        //    //    var requestBody = toProcess.RedirectContext.RequestResponse.RequestBodyBytes.ConvertToString();

        //    //    try
        //    //    {
        //    //        toProcess.RedirectContext.ResponseMessage = await toProcess.Dispatcher.SendRequestToEndpointAsync(
        //    //            new DispatcherMessage(toProcess.RedirectContext)
        //    //            {
        //    //                GlobalInputBody = requestBody,

        //    //            });
        //    //        //toProcess.RedirectContext.RequestResponse.EsbResponseTimes = toProcess.RedirectContext.ResponseMessage.SmallReqResModel.EsbResponseTimes;
        //    //        //toProcess.RedirectContext.RequestResponse.ProxyResponseTimes = toProcess.RedirectContext.ResponseMessage.SmallReqResModel.ProxyResponseTimes;
        //    //        ////toProcess.RedirectContext.RequestResponse.OutComingHttpResponseBody = toProcess.RedirectContext.ResponseMessage.SmallReqResModel.OutcomingHttpResponseBody;
        //    //    }
        //    //    catch (Exception ex)
        //    //    {
        //    //        toProcess.RedirectContext.RequestResponse.EsbResponseTimes = ex.Data["EsbResponseTimes"]?.ToString();
        //    //        toProcess.RedirectContext.RequestResponse.ProxyResponseTimes = ex.Data["ProxyResponseTimes"]?.ToString();
        //    //        throw;
        //    //    }
        //}


        public async Task HandleSync(RequestContext requestContext)
        {
            var requestResponse = (RequestResponseModel)requestContext.RequestResponse;

            _logger?.HttpRequestHandlerSendDispatcherMessage(requestResponse?.Module?.RequestModuleApi?.LogState);
            var toProcess = new ToProcess
            {
                TransactionReverser = ReverseSterategyFactory.Create(((RequestResponseModel)requestContext.RequestResponse).Module.RequestModuleApi),
                RequestManager = _requestManager,
                ExceptionServiceHandlers = _exceptionServiceHandlers,
                Logger = _logger,
                GroupPipelineHandler = _groupCallHandler,
                MainRequestContext = requestContext
            };

            var runningSterategy = RunningSterategyFactory.Get(requestContext);
            await runningSterategy.RunAsync(toProcess);

        }

        #region PrivateMethods

        public int GetServiceBusVersion(DispatcherMessage dispatcherMessage)
        {
            try
            {
                var acceptVersionHeader = dispatcherMessage.RequestHeaders["Accept-Version"].FirstOrDefault();
                return acceptVersionHeader.ToSafeInt(1);
            }
            catch (Exception ex)
            {
                return 1;
            }
        }

        //private async Task<Message> CalcExceptionMessage(Exception ex)
        //{
        //    switch (ex)
        //    {
        //        case ServiceBusServerException serverEx:
        //            {
        //                return await _requestManager.GetResultMessageByTitle(serverEx.ExceptionMessage.UserMessageName);
        //            }
        //        case ServiceBusClientException clientEx:
        //            {
        //                return await _requestManager.GetResultMessageByTitle(clientEx.ExceptionMessage.UserMessageName);
        //            }
        //        case MediatorException mediatorEx:
        //            {
        //                return await _requestManager.GetResultMessageByRsCode(mediatorEx.RsCode);
        //            }
        //        default:
        //            {
        //                return await _requestManager.GetResultMessageByRsCode(0);
        //            }
        //    }
        //}

        #endregion
    }
}
