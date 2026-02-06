using Mediator.In.Insurance.InquirySalesTransaction.Commands;
using Mediator.In.Insurance.InquirySalesTransaction.Models;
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
using System.Threading.Tasks;

namespace Mediator.In.Insurance.InquirySalesTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                var (Success, rsCode) = await requestManager.CheckTransactionIdFormat(request.TransactionId, dispatcherMessage.Client);
                if (!Success)
                    throw new MediatorException("InvalidTrx", rsCode);

                dispatcherMessage.DbRequest = DbRequestModel.Create(
                 requestId: dispatcherMessage.RequestId,
                 connectionName: dispatcherMessage.ApiOptions["In-Insurance-GetTrxInfoConnectionName"],
                 timeOut: dispatcherMessage.ApiOptions["In-Insurance-GetTrxInfoTimeOutCommand"].ToSafeInt(),
                 maxRetryCount: dispatcherMessage.ApiOptions["In-Insurance-GetTrxInfoMaxRetryCount"].ToSafeInt(),
                 commandText: Command.GenerateCommand(dispatcherMessage.ApiOptions["In-Insurance-GetTrxInfoDbKind"]),
                 parameters: new Dictionary<string, object>() { { "p_transactionId", request.TransactionId } },
                 dbKind: (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["In-Insurance-GetTrxInfoDbKind"]),
                 commandOperator: DbCommandOperator.QueryAsync,
                 useSingletonConnection: dispatcherMessage.ApiOptions["In-Insurance-GetTrxInfoUseSingletonConnection"].ToSafeBool()
             );

            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<List<ResponseModel>>();

                dispatcherMessage.EndPointResponse = await ResultModel.Set(response?.FirstOrDefault(), requestManager);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }


    }
}