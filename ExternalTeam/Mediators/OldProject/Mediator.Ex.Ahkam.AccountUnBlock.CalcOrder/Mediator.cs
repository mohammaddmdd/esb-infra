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
using Mediator.Ex.Ahkam.AccountUnBlock.CalcOrder.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Ahkam.AccountUnBlock.CalcOrder.Helpers;

namespace Mediator.Ex.Ahkam.AccountUnBlock.CalcOrder
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = body.JsonDeserialize<InputRequest>();

                var bankId = dispatcherMessage.ApiOptions["BankId"];
                var organizations = dispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-Organization"].Split(',')?.ToList();
                var bankCodes = dispatcherMessage.ApiOptions.ContainsKey("EdghamBankCodes")
                                  ? dispatcherMessage.ApiOptions["EdghamBankCodes"]?.Split(',')
                                  : null;

                await inputRequest.Validate(requestManager, organizations, bankId, bankCodes);

                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);
            }
        }
    }
}