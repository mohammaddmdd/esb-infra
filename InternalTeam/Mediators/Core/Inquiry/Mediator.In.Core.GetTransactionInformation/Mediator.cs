using Mediator.In.Core.GetTransactionInformation.Commands;
using Mediator.In.Core.GetTransactionInformation.Helpers;
using Mediator.In.Core.GetTransactionInformation.Models;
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
using System.Security.Cryptography;

namespace Mediator.In.Core.GetTransactionInformation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.InputValidation(inputRequestModel);

                if (dispatcherMessage.ApiOptions.ContainsKey("ESB-In-UseCacheForRejectInquiry") && dispatcherMessage.ApiOptions["ESB-In-UseCacheForRejectInquiry"].ToSafeBool())
                {

                    logger.MediatorInFlowData("TransactionInquiryCacheEnabled");
                    var hash = BitConverter.ToString(MD5.HashData(dispatcherMessage.BodyBytes)).Replace("-", "");
                    var getResult = await cacheService.GetKey<string>($"FinalTrxInquiry:{hash}");
                    if (getResult != null)
                    {
                        logger.MediatorInFlowData("TransactionInquiryRejectCahedNotPassed");
                        var message = await requestManager.GetResultMessageByRsCode(5707);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message).ToSafeJson();
                        dispatcherMessage.FlowState = false;
                        return;
                    }

                    await cacheService.SetKey($"FinalTrxInquiry:{hash}", dispatcherMessage.BodyBytes.ConvertToString(),
                        TimeSpan.FromMinutes(dispatcherMessage.ApiOptions["ESB-In-InquiryRejectCaheTime"].ToSafeInt()));
                }


                var hasAsyncTrackerId = string.IsNullOrEmpty(inputRequestModel.TransactionId);
                if (hasAsyncTrackerId)
                {
                    logger.LogInformation(@$"AsyncTrackerId is : {inputRequestModel.AsyncTrackerId}");
                    dispatcherMessage.SetExtraValue("AsyncTrackerId", inputRequestModel.AsyncTrackerId);
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.BTM.AsyncRequestReport");
                    return;
                }


                var isSecondCall = dispatcherMessage.GetExtraValue<bool>("IsSecondCall");

                if (!isSecondCall)
                {
                    string connectionName = dispatcherMessage.ApiOptions["GetTrxInfoConnectionName"];
                    int timeOut = dispatcherMessage.ApiOptions["GetTrxInfoTimeOutCommand"].ToSafeInt();
                    int maxTryCount = dispatcherMessage.ApiOptions["GetTrxInfoMaxRetryCount"].ToSafeInt();
                    DbKind dbkind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["GetTrxInfoDbKind"]);
                    bool useSingletonConnection = dispatcherMessage.ApiOptions["GetTrxInfoUseSingletonConnection"].ToSafeBool();

                    dispatcherMessage.DbRequest = DbRequestModel.Create(
                        requestId: dispatcherMessage.RequestId,
                        connectionName: connectionName,
                        timeOut: timeOut,
                        maxRetryCount: maxTryCount,
                        commandText: dbkind == DbKind.Sql ? Command.CreateSqlCommandRequest() : Command.CreateOracleCommandRequest(),
                        parameters: new Dictionary<string, object>() { { "TransactionId", inputRequestModel.TransactionId } },
                        dbKind: dbkind,
                        commandOperator: DbCommandOperator.QueryAsync,
                        useSingletonConnection: useSingletonConnection);
                }
                else
                {
                    string connectionName = dispatcherMessage.ApiOptions["GetTrxInfoConnectionName-MigratedDb"];
                    int timeOut = dispatcherMessage.ApiOptions["GetTrxInfoTimeOutCommand-MigratedDb"].ToSafeInt();
                    int maxTryCount = dispatcherMessage.ApiOptions["GetTrxInfoMaxRetryCount-MigratedDb"].ToSafeInt();
                    DbKind dbkind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["GetTrxInfoDbKind-MigratedDb"]);
                    bool useSingletonConnection = dispatcherMessage.ApiOptions["GetTrxInfoUseSingletonConnection-MigratedDb"].ToSafeBool();
                    dispatcherMessage.DbRequest = DbRequestModel.Create(
                      requestId: dispatcherMessage.RequestId,
                      connectionName: connectionName,
                      timeOut: timeOut,
                      maxRetryCount: maxTryCount,
                      commandText: dbkind == DbKind.Sql ? Command.CreateSqlCommandRequest() : Command.CreateOracleCommandRequest(),
                      parameters: new Dictionary<string, object>() { { "TransactionId", inputRequestModel.TransactionId } },
                      dbKind: dbkind,
                      commandOperator: DbCommandOperator.QueryAsync,
                      useSingletonConnection: useSingletonConnection);

                }


                dispatcherMessage.SetExtraValue("IsSecondCall", true);
                logger.LogInformation(@$"TransactionId is : {inputRequestModel.TransactionId}");
                logger.LogInformation(@$"CommandText is : {dispatcherMessage.DbRequest.CommandText}");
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

                if ((response == null || !response.Any()))
                {

                    if (dispatcherMessage.MediatorNamespaces.LastIndexOf("Mediator.In.Core.GetTransactionInformation") == dispatcherMessage.MediatorIndex)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1108);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, null).ToSafeJson();

                    }
                    else
                        return;
                }

                else
                {
                    var firstResult = response.FirstOrDefault();
                    Message message = new Message();
                    if (firstResult.TransactionStatus == null && firstResult.TransactionKind == null
                        && string.IsNullOrEmpty(firstResult.TransactionCode) && firstResult.TransactionDate == null && string.IsNullOrEmpty(firstResult.DocumentNumber))
                    {
                        message = await requestManager.GetResultMessageByRsCode(1108);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, null).ToSafeJson();
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(1);
                        if (!string.IsNullOrEmpty(firstResult.TransactionKind))
                        {
                            if (firstResult.TransactionKind == "SETTLEMENT_TOOL_PAYA")
                            {
                                firstResult.TransactionKind = "CompleteSettlement";
                                dispatcherMessage.SetExtraValue("TransactionKind", "Paya");
                            }
                            else if (firstResult.TransactionKind == "SETTLEMENT_TOOL_SATNA")
                            {
                                firstResult.TransactionKind = "CompleteSettlement";
                                dispatcherMessage.SetExtraValue("TransactionKind", "Satna");
                            }
                            else if (firstResult.TransactionKind == "SETTLEMENT_TOOL_DEPOSIT")
                            {
                                // message = await requestManager.GetResultMessageByRsCode(2114);
                                //dispatcherMessage.EndPointResponse = ResultModel.Set(message, null).ToSafeJson();
                                //dispatcherMessage.FlowState = false;
                                //return;
                                firstResult.TransactionKind = "CompleteSettlement";
                                dispatcherMessage.SetExtraValue("TransactionKind", "IssueDocument");
                            }

                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, firstResult).ToSafeJson();
                        var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.LastOrDefault(s => s.NameSpace == "Mediator.In.Core.GetTransactionInformation");
                        index.IsActive = false;

                        // delete next mediator 
                    }
                }



                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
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
