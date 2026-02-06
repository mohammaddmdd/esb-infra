using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Order.Shared;
using Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Order.Models;

namespace Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var username = dispatcherMessage.ApiOptions[BankCertInfoConsts.CbiUsername];
                var password = dispatcherMessage.ApiOptions[BankCertInfoConsts.CbiPassword];

                await inputRequest.Validate(username, password, requestManager);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = BankCertInfoConsts.JsonContentType;
                dispatcherMessage.SetExtraValue(BankCertInfoConsts.BankCertInfo, inputRequest.CertID);
            }
            catch (MediatorException ex)
            {                
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
