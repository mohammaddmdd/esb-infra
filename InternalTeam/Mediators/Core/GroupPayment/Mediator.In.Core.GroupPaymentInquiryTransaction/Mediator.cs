using Mediator.In.Core.GroupPaymentInquiryTransaction.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.GroupPaymentInquiryTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                dispatcherMessage.DbRequest = OutputRequestModel.Create(inputRequestModel, dispatcherMessage, logger);
                logger.LogInformation(@$"CommandText is : {dispatcherMessage.DbRequest.CommandText}");
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<List<ResponseModel>>();
                var message = await requestManager.GetResultMessageByRsCode(response == null || !response.Any()? 1108: 1);

                if (message.RsCode != 1108)
                {
                    var result = response?.FirstOrDefault();
                    if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.In.Core.GroupPaymentInquiryFromCore"))
                    {
                        if (result.ProgressState == ProgressState.Done && result.TransactionStatus == TransactionState.Verified)
                            dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", result.ToSafeJson());
                        
                        else
                        {
                            if (result.TransactionStatus == TransactionState.Failed)
                            {
                                message.FaMessage = result.Message;
                                message.RsCode = result.RsCode.ToSafeInt();
                            }
                                
                            else
                                message = await requestManager.GetResultMessageByRsCode(2593);
                            dispatcherMessage.FlowState = false;
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                    }
                    else
                    {
                        if ((result.ProgressState == ProgressState.Done && result.TransactionStatus == TransactionState.Verified) || result.ProgressState == ProgressState.Ready)
                        {
                            dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", result.ToSafeJson());
                        }
                        else
                        {
                            dispatcherMessage.FlowState = false;
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, result);
                        }
                    } 
                  
                }
                else
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    dispatcherMessage.FlowState = false;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
