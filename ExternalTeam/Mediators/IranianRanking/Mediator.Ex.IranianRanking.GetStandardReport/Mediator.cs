using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.IranianRanking.GetStandardReport.Models;
using Mediator.Ex.IranianRanking.GetStandardReport.Helpers;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
//ESBEX-3651
namespace Mediator.Ex.IranianRanking.GetStandardReport
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var iranianRankingToken = dispatcherMessage.GetExtraValue<string>("IranianRankingToken");
                if (string.IsNullOrWhiteSpace(iranianRankingToken))
                    throw new MediatorException("IranianRankingTokenIsEmpty", 0);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var headers = new Dictionary<string, string>()
                {
                    { "Authorization", $"{iranianRankingToken}" },
                };
                HeadersHelper.AddHeaders(dispatcherMessage, headers);
                var outputRequest = OutputRequest.Set(inputRequest);
                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.ContentType = "text/plain";
                dispatcherMessage.HttpMethod = HttpMethodType.Get;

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
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", 4129);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ResponseIsNull", 4129);

                Message message;
                Result result;

                var successStatuses = dispatcherMessage.ApiOptions["Ex-IranianRanking-SuccessStatusResponse"].SplitString(",").Select(long.Parse).ToList();

                if (successStatuses.Any(x => x == response.Status))
                {
                    if (response.Data is null)
                    {
                        message = await requestManager.GetResultMessageByRsCode(4952);
                        var messageValue = response.Message.FirstOrDefault().Value;
                        if (!string.IsNullOrWhiteSpace(messageValue))
                            message.FaMessage = messageValue;
                        result = SuccessResult.Set(message);
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(1);

                        var isLegal = !string.IsNullOrWhiteSpace(response.Data.PersonInformation?.CompanyType)
                             || !string.IsNullOrWhiteSpace(response.Data.PersonInformation?.RegistrationNumber);

                        result = SuccessResult.Set(message, response, isLegal);
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(4258);
                    if (response.MessageList != null && response.MessageList.Any())
                    {
                        if (response.MessageList.Count == 1)
                        {
                            var msg = response.MessageList.FirstOrDefault();
                            if (!string.IsNullOrWhiteSpace(msg))
                                message.FaMessage = msg;
                            result = FailedResult.Set(message);
                        }
                        else
                        {
                            List<ErrorItem> errors = new List<ErrorItem>();
                            foreach (var errorMessage in response.MessageList)
                                errors.Add(new ErrorItem() { Code = 1066, Desc = errorMessage });
                            result = FailedResult.Set(message, errors: errors);
                        }
                    }
                    else
                        result = FailedResult.Set(message);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}