using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.TaxPayer.AccountBalanceRequest.Order.Models;
using Mediator.Ex.TaxPayer.AccountBalanceRequest.Order.Shared;
using Mediator.Ex.TaxPayer.AccountBalanceRequest.Order.Helpers;

namespace Mediator.Ex.TaxPayer.AccountBalanceRequest.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var nationalIds = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.NationalIdsWhiteList).SplitString(",");
                var ibans = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.IbansWhiteList).SplitString(",");

                if (nationalIds.Any() || ibans.Any())
                    if (!nationalIds.Any(x => x.Equals(inputRequest.CustomerId)) && !ibans.Any(x => x.Equals(inputRequest.Iban, StringComparison.OrdinalIgnoreCase)))
                    {
                        var result = Result.Create(await requestManager.GetResultMessageByRsCode(3132));
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                        dispatcherMessage.FlowState = false;
                        return;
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