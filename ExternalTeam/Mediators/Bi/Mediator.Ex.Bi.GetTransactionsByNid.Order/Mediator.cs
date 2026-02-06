using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Bi.GetTransactionsByNid.Order.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Bi.GetTransactionsByNid.Order.Shared;
using Mediator.Ex.Bi.GetTransactionsByNid.Order.Helpers;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;

namespace Mediator.Ex.Bi.GetTransactionsByNid.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var useCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                if (useCache && inputRequest?.PageDetails != null && inputRequest.PageDetails.Any())
                {
                    List<TransactionByNidPage> itemsToRemove = new();
                    foreach (var item in inputRequest.PageDetails)
                    {
                        var redisKey = $"TaxPayer:{inputRequest.NationalCode}:{item.PageIndex}:{item.PageSize}:{inputRequest.ReferenceNumber}";
                        var cachedData = await cacheService.GetKey<string>(redisKey);
                        if (!string.IsNullOrWhiteSpace(cachedData))
                            itemsToRemove.Add(item);
                    }

                    foreach (var item in itemsToRemove)
                        inputRequest.PageDetails.Remove(item);

                    if (!inputRequest.PageDetails.Any())
                    {
                        var result = Result.Create(await requestManager.GetResultMessageByRsCode(4961));
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();                        
                        dispatcherMessage.FlowState = false;
                        return;
                    }                    
                }   
                
                dispatcherMessage.IsPreMediationStep = true;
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
    }
}