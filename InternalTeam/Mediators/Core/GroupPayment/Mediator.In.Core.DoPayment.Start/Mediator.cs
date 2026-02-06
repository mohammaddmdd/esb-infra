using Mediator.In.Core.DoPayment.Start.Commands;
using Mediator.In.Core.DoPayment.Start.Models;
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

namespace Mediator.In.Core.DoPayment.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["ESB-IN-GroupPaymentDbKind"]);
                dispatcherMessage.DbRequest = DbRequestModel.Create(
                     requestId: dispatcherMessage.RequestId,
                     connectionName: dispatcherMessage.ApiOptions["ESB-IN-GroupPaymentConnectionName"],
                     timeOut: dispatcherMessage.ApiOptions["ESB-IN-GroupPaymentTimeOutCommand"].ToSafeInt(),
                     maxRetryCount: dispatcherMessage.ApiOptions["ESB-IN-GroupPaymentMaxRetryCount"].ToSafeInt(),
                     commandText: dbKind == DbKind.Sql? Command.CreateSqlCommandRequest(): Command.CreateOracleCommandRequest(),
                     parameters: new Dictionary<string, object>() { {"p_transactionId", inputRequestModel.TransactionId } },
                     dbKind: dbKind,
                     commandOperator: DbCommandOperator.QueryAsync,
                     useSingletonConnection: dispatcherMessage.ApiOptions["ESB-IN-GroupPaymentUseSingletonConnection"].ToSafeBool()
                     );
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<List<ResultDataModel>>();
                var message = await requestManager.GetResultMessageByRsCode(response != null && response.Any() ? 1 : 1108);
                if(response!=null && response.Any())
                {
                    var result = response.FirstOrDefault();
                    if(result.TransactionStatus == TransactionState.Success && result.ProgressState == ProgressState.Ready)
                    {
                        dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", result.ToJson());
                    }
                    else
                    {
                        if (result.TransactionStatus == TransactionState.Verified && result.ProgressState == ProgressState.Done)
                            message = await requestManager.GetResultMessageByRsCode(4457);
                             
                        else if (result.TransactionStatus != TransactionState.Failed)
                            message = await requestManager.GetResultMessageByRsCode(2593);
                        else
                            message = await requestManager.GetResultMessageByRsCode(4455);
                           
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        dispatcherMessage.FlowState = false;
                    }

                }
                else
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    dispatcherMessage.FlowState = false;
                }

                dispatcherMessage.ContentType = "application/json";
            
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
