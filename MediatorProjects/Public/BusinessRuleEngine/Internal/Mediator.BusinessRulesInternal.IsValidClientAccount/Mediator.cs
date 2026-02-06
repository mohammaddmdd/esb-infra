using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.BusinessRulesInternal.IsValidClientAccount
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var client = dispatcherMessage.Client;
                var reqModel = dispatcherMessage.Body.JsonDeserialize<RequestModel>();

                //var reqModel1 = dispatcherMessage.Body.JsonDeserialize<RuleEngineInternalMediatorModel>();

                var accountNumber = reqModel.AccountNumber.Values.Count != 0 ? reqModel.AccountNumber.Values?.First()?.ToString() : null;
                var pureReqModel = new 
                { 
                    accountNumber
                }
                .ToJson()
                .JsonDeserialize<PureRequestModel>();


                if (!string.IsNullOrEmpty(dispatcherMessage.Client.ValidAccounts) && 
                    (dispatcherMessage.Client.ValidAccounts.Split(',')?.Count() > 0) &&
                    !dispatcherMessage.Client.ValidAccounts.Split(',').Any(x => x.Trim() == accountNumber)
                    )
                {
                    List<ErrorItem> erroItem = new List<ErrorItem>();
                    erroItem.Add(new ErrorItem() { Code = 1038, ParamName = "AccountNumber" });
                    throw new MediatorException("اطلاعات ورودي اشتباه مي باشد.", 1038, erroItem);
                }
                var message = await requestManager.GetResultMessageByRsCode(1);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage
                }.ToSafeJson();
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

    }

}
