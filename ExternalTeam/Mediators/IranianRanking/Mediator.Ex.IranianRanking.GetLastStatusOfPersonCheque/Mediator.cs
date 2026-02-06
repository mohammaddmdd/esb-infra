using Mediator.Ex.IranianRanking.GetLastStatusOfPersonCheque.Helpers;
using Mediator.Ex.IranianRanking.GetLastStatusOfPersonCheque.Shared;
using Mediator.Ex.IranianRanking.GetLastStatusOfPersonCheque.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;

//ESBEX-3253//ESBEX-3651
namespace Mediator.Ex.IranianRanking.GetLastStatusOfPersonCheque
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

                dispatcherMessage.ContentType = MediatorConst.TextPlainContentType;
                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;

                CalculateHeaders(dispatcherMessage, iranianRankingToken);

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

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                Result result;
                List<ErrorItem> errors = null;
                var successStatuses = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.SuccessStatuses).SplitString(",").Select(long.Parse).ToList();

                if (successStatuses.Any(s => s == response.Status.GetValueOrDefault((int)RsCodeType.UnknownError)))
                {
                    if (response.Data is null)
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InformationNotReceivedFromServerSide);

                        //var messageValue = response.Message.FirstOrDefault().Value;
                        //if (!string.IsNullOrWhiteSpace(messageValue))
                        //    message.FaMessage = messageValue;
                        if (response.Message != null && response.Message.Message.AnyNotNull())
                        {
                            if (response.Message.Message.Count == 1)
                            {
                                if (!string.IsNullOrWhiteSpace(response.Message.Message.FirstOrDefault()))
                                    message.FaMessage = response.Message.Message.FirstOrDefault();
                                result = Result.Create(message, response);
                            }
                            else
                            {
                                foreach (var errorMessage in response.Message.Message)
                                    errors.Add(new ErrorItem() { Code = (int)RsCodeType.InvalidData, Desc = errorMessage });
                                result = Result.Create(message, errors: errors);
                            }

                        }
                        else if (response.MessageList != null && response.MessageList.Count != 0)
                        {
                            if (response.MessageList.Count == 1)
                            {
                                var msg = response.MessageList.FirstOrDefault();
                                if (!string.IsNullOrWhiteSpace(msg))
                                    message.FaMessage = msg;
                                result = Result.Create(message, response);
                            }
                            else
                            {
                                foreach (var errorMessage in response.MessageList)
                                    errors.Add(new ErrorItem() { Code = (int)RsCodeType.InvalidData, Desc = errorMessage });
                                result = Result.Create(message, errors: errors);
                            }
                        }
                        else
                            result = Result.Create(message, response);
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

                    //if (response.MessageList != null && response.MessageList.Count != 0)
                    //{
                    //if (response.MessageList.Count == 1)
                    //{
                    //    var msg = response.MessageList.FirstOrDefault();
                    //    if (!string.IsNullOrWhiteSpace(msg))
                    //        message.FaMessage = msg;
                    //}
                    //else
                    //{
                    //    errors = [];
                    //    foreach (var errorMessage in response.MessageList)
                    //        errors.Add(new ErrorItem() { Code = (int)RsCodeType.InvalidData, Desc = errorMessage });
                    //}
                    if (response.Message != null && response.Message.Message.AnyNotNull())
                    {
                        if (response.Message.Message.Count == 1)
                        {
                            if (!string.IsNullOrWhiteSpace(response.Message.Message.FirstOrDefault()))
                                message.FaMessage = response.Message.Message.FirstOrDefault();
                            result = Result.Create(message, response);
                        }
                        else
                        {
                            foreach (var errorMessage in response.Message.Message)
                                errors.Add(new ErrorItem() { Code = (int)RsCodeType.InvalidData, Desc = errorMessage });
                            result = Result.Create(message, errors: errors);
                        }
                    }
                    else if(response.MessageList != null && response.MessageList.Count != 0)
                    {
                        if (response.MessageList.Count == 1)
                        {
                            var msg = response.MessageList.FirstOrDefault();
                            if (!string.IsNullOrWhiteSpace(msg))
                                message.FaMessage = msg;
                            result = Result.Create(message, response);
                        }
                        else
                        {
                            foreach (var errorMessage in response.MessageList)
                                errors.Add(new ErrorItem() { Code = (int)RsCodeType.InvalidData, Desc = errorMessage });
                            result = Result.Create(message, errors: errors);
                        }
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

        #region PrivateMethod

        public static void CalculateHeaders(DispatcherMessage dispatcherMessage, string token)
        {
            var header = new Dictionary<string, string>()
            {
                { MediatorConst.Authorization , token }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, header);
        }

        #endregion
    }
}