using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.BTM.EdghamTransactionReport
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var reqModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (reqModel.FromDateTime > reqModel.ToDateTime)
                    throw new MediatorException("تاریخ پایان کوچکتر از تاریخ شروع است", 1038);

                if ((reqModel.ToDateTime - reqModel.FromDateTime).TotalDays > (await requestManager.GetMediatorServiceOption("MaxDayTransactionReport")).ToSafeInt())
                    throw new MediatorException("Invalid date range", 1116);

                reqModel.ClientId = dispatcherMessage.ClientId;

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(reqModel.ToJson());
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }
    }
}
