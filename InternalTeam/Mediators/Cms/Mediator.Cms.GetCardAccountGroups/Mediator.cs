using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Polly;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Cms.GetCardAccountGroups
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {
                { "userName", mediatorOptions["CMSHttpUsername"] },
                { "password", mediatorOptions["CMSHttpPassword"] },
                {"serviceName","getCardAccountGroups" }
            };
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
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
                IResponse response = null;
                await Policy<IResponse>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<FailedResponseModel>())
                    .ExecuteAsync(async () => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<SuccessResponseModel>());

                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);

                if (response is SuccessResponseModel successResponseModel)
                {
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            message.RsCode,
                            IsSuccess = true,
                            Message = message.FaMessage,
                            ResultData = successResponseModel.CardAccountGroups.Select(cardAccountGroup => new
                            {
                                cardAccountGroup.Id,
                                cardAccountGroup.Code,
                                cardAccountGroup.Name,
                                cardAccountGroup.ParentId,
                                cardAccountGroup.ParentName,
                                cardAccountGroup.InheritedCreditProfileId,
                                cardAccountGroup.InheritedCreditProfileName,
                                cardAccountGroup.InheritedDebtorProfileId,
                                cardAccountGroup.InheritedDebtorProfileName,
                                cardAccountGroup.InheritedFeeProfileId,
                                cardAccountGroup.InheritedFeeProfileName,
                                cardAccountGroup.InheritedPaymentProfileId,
                                cardAccountGroup.InheritedPaymentProfileName,
                                cardAccountGroup.InheritedInterestProfileId,
                                cardAccountGroup.InheritedInterestProfileName,
                                cardAccountGroup.InheritedDefferedInterestProfileId,
                                cardAccountGroup.InheritedDefferedInterestProfileName,
                                cardAccountGroup.ForRegisterCardAccReqSvc,
                                cardAccountGroup.IsActive,
                            })

                        }.ToJson();
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, successResponseModel.Message);
                    }
                }
                else
                {
                    var failedResponse = response as FailedResponseModel;
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, failedResponse.Message);
                }
                dispatcherMessage.ContentType = "application/json";

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        private string SetUnsuccessResponse(int rsCode, string responseMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = responseMessage
            }.ToJson();
        }
    }
}
