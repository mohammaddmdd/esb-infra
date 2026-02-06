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
using Mediator.Ex.IranianRanking.GetBasicReport.Models;
using Mediator.Ex.IranianRanking.GetBasicReport.Shares;
using Mediator.Ex.IranianRanking.GetBasicReport.Helpers;
using HeadersHelper = Mediator.Ex.IranianRanking.GetBasicReport.Helpers.HeaderHelper;

//ESBEX-3096
namespace Mediator.Ex.IranianRanking.GetBasicReport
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

                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.RegisterBasicReportMediatorName}");
                if (string.IsNullOrWhiteSpace(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                var headers = new Dictionary<string, string>()
                {
                    { MediatorConst.Authorization, $"{iranianRankingToken}" },
                };

                HeadersHelper.AddHeaders(dispatcherMessage, headers);
                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.ContentType = MediatorConst.TextContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                
                var delayConfig = CommonHelper.GetStaticOrApiOption(dispatcherMessage, "Ex-IranianRanking-DelayTimeMiliSec");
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
                IResult result;

                var flowState = false;
                var successStatuses = dispatcherMessage.ApiOptions[MediatorConst.SuccessStatuses].SplitString(",").Select(long.Parse).ToList();

                if (successStatuses.Any(x => x == response.Status.GetValueOrDefault((int)RsCodeType.UnknownError)))
                {
                    if (response.Data is null)
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InformationNotReceivedFromServerSide);
                        var messageValue = response.Message?.FirstOrDefault().Value;
                        if (!string.IsNullOrWhiteSpace(messageValue))
                            message.FaMessage = messageValue;
                        result = Result.Create(message);
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);

                        if (!string.IsNullOrWhiteSpace(response.Data.PersonInformation?.CompanyType)
                             || !string.IsNullOrWhiteSpace(response.Data.PersonInformation?.RegistrationNumber))
                        {
                            result = ResultLegalPerson.Create(message, response);
                            dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", ((ResultLegalPerson)result).ResultData.ToSafeJson());
                        }
                        else
                        {
                            result = ResultRealPerson.Create(message, response);
                            dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", ((ResultRealPerson)result).ResultData.ToSafeJson());
                        }
                        flowState = true;
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.FailedResponseFromServiceProvider);
                    if (response.MessageList != null && response.MessageList.Any())
                    {
                        if (response.MessageList.Count == 1)
                        {
                            var msg = response.MessageList.FirstOrDefault();
                            if (!string.IsNullOrWhiteSpace(msg))
                                message.FaMessage = msg;
                            result = Result.Create(message);
                        }
                        else
                        {
                            List<ErrorItem> errors = new List<ErrorItem>();
                            foreach (var errorMessage in response.MessageList)
                            {
                                errors.Add(new ErrorItem() { Code = (int)RsCodeType.InvalidData, Desc = errorMessage });
                            }
                            result = Result.Create(message, errors: errors);
                        }
                    }
                    else
                        result = Result.Create(message);
                }

                dispatcherMessage.FlowState = flowState;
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