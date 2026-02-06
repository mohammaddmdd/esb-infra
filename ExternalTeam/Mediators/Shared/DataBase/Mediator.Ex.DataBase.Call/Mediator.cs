using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.DataBase.Call.Models;

namespace Mediator.Ex.DataBase.Call
{
    public class Mediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestInput = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                
                dispatcherMessage.DbRequest = DbRequestModel.Create(
                 requestId: requestInput.requestId,
                 connectionName: requestInput.ConnectionName,
                 timeOut: requestInput.Timeout,
                 maxRetryCount: requestInput.MaxRetryCount,
                 commandText: requestInput.CommandText,
                 parameters: requestInput.Parameters,
                 dbKind: requestInput.DbKind,
                 commandOperator: requestInput.CommandOperator,
                 useSingletonConnection: requestInput.UseSingletonConnection
             );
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            
        }
    }
}
