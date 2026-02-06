using Mediator.AchGetIssueReverseTrxData.Models;
using Mediator.AchGetIssueReverseTrxData.Shared;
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

namespace Mediator.AchGetIssueReverseTrxData 
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                string outputRequest;
                Dictionary<string, object> parameters;
                var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["ESBTrustDbKind"]);
                if (dbKind == DbKind.Oracle)
                {
                    outputRequest = OutputRequest.CreateOracleCommandRequest();
                    parameters = new Dictionary<string, object>() { { ":TRANSACTION_CODE", request.TransactionNumber } };
                }
                else
                {
                    outputRequest = OutputRequest.CreateSqlCommandRequest();
                    parameters = new Dictionary<string, object>() { { "TRANSACTION_CODE", request.TransactionNumber } };
                }

                dispatcherMessage.DbRequest = DbRequestModel.Create(
                 requestId: dispatcherMessage.RequestId,
                 connectionName: dispatcherMessage.ApiOptions["ESBTrustConnectionName"],
                 timeOut: dispatcherMessage.ApiOptions["InquiryTrxTimeOutCommand"].ToSafeInt(),
                 maxRetryCount: dispatcherMessage.ApiOptions["InquiryTrxMaxRetryCountExecute"].ToSafeInt(),
                 commandText: outputRequest,
                 parameters: parameters,
                 dbKind: dbKind,
                 commandOperator: DbCommandOperator.QueryAsync,
                 useSingletonConnection: dispatcherMessage.ApiOptions["ESBTrustConnectionIsSingleton"].ToSafeBool()
                 );
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage?.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var trx = dispatcherMessage.EndPointResponse.JsonDeserialize<List<TransactionResponse>>()?.FirstOrDefault();
                if (trx is null)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1122);
                    var result = Result.Set(message);
                    dispatcherMessage.ContentType = "application/json";
                    return;
                }

                if (trx.TransactionKindStep?.ToUpper() == "ISSUEDOCUMENT" && trx.State == (int)TransactionState.Reversed)
                {
                    var issueDocReverse = trx.ReversedObject?.JsonDeserialize<List<TransactionReverseObject>>()?.FirstOrDefault();

                    if (issueDocReverse == null)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1122);
                        var result = Result.Set(message);
                        dispatcherMessage.ContentType = "application/json";
                        return;
                    }

                    else if (!string.IsNullOrEmpty(issueDocReverse?.TransactionCode))
                        dispatcherMessage.SetExtraValue(MediatorConst.ExtraDataRequest, ExtraDataRequest.CreateByTrxNum(issueDocReverse.TransactionCode).ToSafeJson());
                    else if (!string.IsNullOrEmpty(issueDocReverse?.DocNumber))
                        dispatcherMessage.SetExtraValue(MediatorConst.ExtraDataRequest, ExtraDataRequest.CreateByDocNum(issueDocReverse.DocNumber).ToSafeJson());
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
