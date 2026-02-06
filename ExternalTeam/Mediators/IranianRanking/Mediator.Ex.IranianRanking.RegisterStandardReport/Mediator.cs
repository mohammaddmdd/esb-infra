using Mediator.Ex.IranianRanking.RegisterStandardReport.Models;
using Mediator.Ex.IranianRanking.RegisterStandardReport.Shares;
using Mediator.Ex.IranianRanking.RegisterStandardReport.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HeadersHelper = Mediator.Ex.IranianRanking.RegisterStandardReport.Helpers.HeaderHelper;

//ESBEX-3651
namespace Mediator.Ex.IranianRanking.RegisterStandardReport
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var iranianRankingToken = dispatcherMessage.GetExtraValue<string>(MediatorConst.Token);
                if (string.IsNullOrWhiteSpace(iranianRankingToken))
                    throw new MediatorException("IranianRankingTokenIsEmpty", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);
                var headers = new Dictionary<string, string>()
                {
                    { MediatorConst.Authorization, $"{iranianRankingToken}" },
                };
                HeadersHelper.AddHeaders(dispatcherMessage, headers);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();

                var delayConfig = CommonHelper.GetConfig(dispatcherMessage, "Ex-IranianRanking-DelayTimeMiliSec");
                if (!string.IsNullOrWhiteSpace(delayConfig))
                    await Task.Delay(delayConfig.ToSafeInt());
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {                
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                Result result;
                var successStatuses = dispatcherMessage.ApiOptions[MediatorConst.SuccessStatuses].SplitString(",").Select(long.Parse).ToList();
                if (successStatuses.Any(s => s == response.Status.GetValueOrDefault((int)RsCodeType.UnknownError)))
                {
                    if (response.Data is null)
                    {
                        message = await requestManager.GetResultMessageByRsCode(4952);
                        var messageValue = response.Message.FirstOrDefault().Value;
                        if (!string.IsNullOrWhiteSpace(messageValue))
                            message.FaMessage = messageValue;
                        result = Result.Create(message);
                    }
                    else
                    { 
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                       result = Result.Create(message, response);
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.FailedResponseFromServiceProvider);
                    if (response.MessageList != null && response.MessageList.Any())
                    {
                        var errors = new List<ErrorItem>();
                        if (response.MessageList.Count == 1)
                        {
                            var msg = response.MessageList.FirstOrDefault();
                            if (!string.IsNullOrWhiteSpace(msg))
                                message.FaMessage = msg;
                        }
                        else
                        {
                            foreach (var errorMessage in response.MessageList)                            
                                errors.Add(new ErrorItem() { Code = (int)RsCodeType.InvalidData, Desc = errorMessage });                            
                        }
                        result = Result.Create(message, errors: errors);
                    }
                    else
                        result = Result.Create(message);
                }
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
