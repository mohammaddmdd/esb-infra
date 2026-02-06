using Mediator.In.BillCharge.InquiryTransactionFromDb.Helpers;
using Mediator.In.BillCharge.InquiryTransactionFromDb.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.BillCharge.InquiryTransactionFromDb
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["In-BillCharge-GetTrxInfoDbKind"]);
                var existResult = await requestManager.CheckTransactionIdExistanse(inputModel.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);

                if (existResult.IsSuccess && existResult.IsExists)
                {
                    var requestGuid = existResult.Response.ReqBody?.JsonDeserialize<TransactionRequestModel>();

                    if (string.IsNullOrEmpty(requestGuid?.ClientGuid) &&
                        string.IsNullOrEmpty(requestGuid?.Guid))
                    {
                        if (existResult.Response.TransactionKindStep.Contains("ComprehensiveChargePayment"))
                        dispatcherMessage.DbRequest = OutputRequestModel.Create(ChargeCommandGenerator.CreateCommand(dbKind), inputModel.TransactionId, dispatcherMessage, dbKind);
                        else if (existResult.Response.TransactionKindStep.Contains("ComprehensiveBillPayment"))
                            dispatcherMessage.DbRequest = OutputRequestModel.Create(BillCommandGenerator.CreateCommand(dbKind), inputModel.TransactionId, dispatcherMessage, dbKind);
                        else if (existResult.Response.TransactionKindStep.Contains("IssueDocument,ShopTopUPCharge"))
                            dispatcherMessage.DbRequest = OutputRequestModel.Create(DirectChargeCommandBuilder.CreateCommand(dbKind), inputModel.TransactionId, dispatcherMessage, dbKind);

                        else
                            throw new MediatorException("InvalidTrxKindStep", 1108); 
                    }
                    else
                    {
                        var userName = dispatcherMessage.ApiOptions["BillChargeUsername"]; 
                       

                        if (!string.IsNullOrEmpty(requestGuid?.Guid))
                        {
                            if (requestGuid.Guid.StartsWith(userName))
                                requestGuid.Guid = requestGuid.Guid.Replace(userName, string.Empty);
                            var extraValue = new ExtraValueModel()
                            {
                                Guid = requestGuid.Guid
                            };
                            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.BILLCHARGE.TRANSACTIONDETAILS", extraValue.ToJson());
                            dispatcherMessage.IsPreMediationStep = true;


                        }
                        else if (!string.IsNullOrEmpty(requestGuid?.ClientGuid))
                        {
                            if (requestGuid.ClientGuid.StartsWith(userName))
                                requestGuid.ClientGuid = requestGuid.ClientGuid.Replace(userName, string.Empty);

                            var extraValue = new ExtraValueModel()
                            {
                                Guid = requestGuid.ClientGuid
                            };
                            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.BILLCHARGE.TRANSACTIONDETAILS", extraValue.ToJson());
                            dispatcherMessage.IsPreMediationStep = true;

                        }
                        else
                            throw new MediatorException("InvalidTransactionType", 0);
                    }
                }
                else
                    throw new MediatorException("TransactionNotFound", existResult.RsCode);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhandeledInflowExc", ex);
                throw new MediatorException("UnhandeledInflowExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<List<OracleResponse>>();

                if (response == null || !response.Any())
                {
                    var message = await requestManager.GetResultMessageByRsCode(1122);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, null);
                    dispatcherMessage.FlowState = false;
                }
                else
                {
                    var transaction = response.OrderBy(t => t.TRANSACTIONTYPE).LastOrDefault();
                    var userName = dispatcherMessage.ApiOptions["BillChargeUsername"];

                    if (transaction.GUID.StartsWith(userName))
                        transaction.GUID = transaction.GUID.Replace(userName, string.Empty);

                    var extraValue = new ExtraValueModel
                    {
                        Guid = transaction.GUID
                    };
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.BILLCHARGE.TRANSACTIONDETAILS", extraValue.ToJson());
                    var message = await requestManager.GetResultMessageByRsCode(1);

                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, transaction);

                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("UnhandeledOutflowExc", ex);
                throw new MediatorException("UnhandeledOutflowExc", 0);
            }

        }
    }
}