using Mediator.In.ModernBanking.SetEndPointAddress.Helper;
using Mediator.In.ModernBanking.SetEndPointAddress.Models;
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
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.ModernBanking.SetEndPointAddress
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                string transactionType = inputRequest.TransactionTypeCode;
                string lastEndpointResponse = "";
                await CommonHelper.ValidateRequest(inputRequest.TransactionTypeCode);
                switch (inputRequest.TransactionTypeCode)
                {

                    case "1":
                    default:
                        lastEndpointResponse = dispatcherMessage.ApiOptions["ModernBankingAddress"] + "/TransferMoney/" + dispatcherMessage.MediadtorEndPoints.LastOrDefault().SplitString("/").Last();
                        transactionType = "1";
                        break;
                    case "2":
                        lastEndpointResponse = dispatcherMessage.ApiOptions["ModernBankingAddress"] + "/Paya/" + dispatcherMessage.MediadtorEndPoints.LastOrDefault().SplitString("/").Last();
                        break;
                    case "3":
                        lastEndpointResponse = dispatcherMessage.ApiOptions["ModernBankingAddress"] + "/Satna/" + dispatcherMessage.MediadtorEndPoints.LastOrDefault().SplitString("/").Last();
                        break;
                    case "4":
                        lastEndpointResponse = dispatcherMessage.ApiOptions["ModernBankingAddress"] + "/BatchPaya/" + dispatcherMessage.MediadtorEndPoints.LastOrDefault().SplitString("/").Last();
                        break;

                }
                dispatcherMessage.SetExtraValue("TransactionTypeCode", transactionType);
                dispatcherMessage.MediadtorEndPoints = new List<string>()
                {
                    "/",
                    lastEndpointResponse
                };
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }


    }
}