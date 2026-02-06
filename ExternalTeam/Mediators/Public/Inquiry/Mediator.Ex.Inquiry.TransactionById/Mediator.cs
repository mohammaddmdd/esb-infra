using Polly;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Inquiry.TransactionById.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Inquiry.TransactionById
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                await request.ValidateAsync(requestManager, dispatcherMessage);

                string outputRequest;
                Dictionary<string, object> parameters;
                var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["ESBTrustDbKind"]);
                if (dbKind == DbKind.Oracle)
                {
                    outputRequest = OutputRequest.CreateOracleCommandRequest();
                    parameters = new Dictionary<string, object>() { { ":TransactionId", request.TransactionId } };
                }
                else
                {
                    outputRequest = OutputRequest.CreateSqlCommandRequest();
                    parameters = new Dictionary<string, object>() { { "TransactionId", request.TransactionId } };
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
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage?.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", 0);

                var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["ESBTrustDbKind"]);
                if (dbKind == DbKind.Oracle)
                {
                    var objects = dispatcherMessage.EndPointResponse.JsonDeserialize<List<Object>>();
                    if (objects is null || !objects.Any())
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1122);
                        var result = Result.Set(message);
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }
                    else
                    {
                        var transactionKind = dispatcherMessage.EndPointResponse.JsonDeserialize<List<TransactionKindResponse>>();
                        if (transactionKind.FirstOrDefault().TransactionKindStep == "SayahFollowCode")
                        {
                            var sayahFollowCodeResponse = dispatcherMessage.EndPointResponse.JsonDeserialize<List<SayahFollowCodeResponse>>();
                            dispatcherMessage.EndPointResponse = ResultSayahFollowCode.Set(await requestManager.GetResultMessageByRsCode(sayahFollowCodeResponse != null && sayahFollowCodeResponse.Any() ? 1 : 1122), sayahFollowCodeResponse).ToSafeJson();
                        }
                        else if (transactionKind.FirstOrDefault().TransactionKindStep == "BillPayment")
                        {
                            var billPaymentResponse = dispatcherMessage.EndPointResponse.JsonDeserialize<List<BillPaymentResponse>>();
                            dispatcherMessage.EndPointResponse = ResultBillPayment.Set(await requestManager.GetResultMessageByRsCode(billPaymentResponse != null && billPaymentResponse.Any() ? 1 : 1122), billPaymentResponse).ToSafeJson();
                        }
                        else if (transactionKind.FirstOrDefault().TransactionKindStep == "ThirdPartyPayment")
                        {
                            var thirdPartyPayment = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ThirdPartyPaymentResponse>>();
                            dispatcherMessage.EndPointResponse = ResultThirdPartyPayment.Set(await requestManager.GetResultMessageByRsCode(thirdPartyPayment != null && thirdPartyPayment.Any() ? 1 : 1122), thirdPartyPayment).ToSafeJson();
                        }
                        else if (transactionKind.FirstOrDefault().TransactionKindStep == "ChargeTopupPayment")
                        {
                            var chargeTopupPayment = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ChargeTopupPaymentResponse>>();
                            dispatcherMessage.EndPointResponse = ResultChargeTopupPayment.Set(await requestManager.GetResultMessageByRsCode(chargeTopupPayment != null && chargeTopupPayment.Any() ? 1 : 1122), chargeTopupPayment).ToSafeJson();
                        }
                        else if (transactionKind.FirstOrDefault().TransactionKindStep.Contains("Satna,FinalizePromissory", StringComparison.OrdinalIgnoreCase))
                        {
                            var finalizePromissory = dispatcherMessage.EndPointResponse.JsonDeserialize<List<FinalizePromissoryResponse>>();
                            dispatcherMessage.EndPointResponse = ResultFinalizePromissory.Set(await requestManager.GetResultMessageByRsCode(finalizePromissory != null && finalizePromissory.Any() ? 1 : 1122), finalizePromissory).ToSafeJson();
                        }
                        else if (transactionKind.FirstOrDefault().TransactionKindStep == "ComprehensiveChargePayment")
                        {
                            var charging = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ChargingResponse>>();
                            dispatcherMessage.EndPointResponse = ResultCharging.Set(await requestManager.GetResultMessageByRsCode(charging != null && charging.Any() ? 1 : 1122), charging).ToSafeJson();
                        }
                        else if (transactionKind.FirstOrDefault().TransactionKindStep == "ComprehensiveBillPayment")
                        {
                            var billCharge = dispatcherMessage.EndPointResponse.JsonDeserialize<List<BillChargeResponse>>();
                            dispatcherMessage.EndPointResponse = ResultBillCharge.Set(await requestManager.GetResultMessageByRsCode(billCharge != null && billCharge.Any() ? 1 : 1122), billCharge).ToSafeJson();
                        }
                        else
                        {
                            var orginalTran = dispatcherMessage.EndPointResponse.JsonDeserialize<List<OriginalTransResponse>>();
                            //dispatcherMessage.EndPointResponse = ResultOrginalTran.Set(await requestManager.GetResultMessageByRsCode(orginalTran != null && orginalTran.Any() ? 1 : 1122), orginalTran.FirstOrDefault()).ToSafeJson();
                            dispatcherMessage.EndPointResponse = ResultOrginalTran.Set(await requestManager.GetResultMessageByRsCode(orginalTran != null && orginalTran.Any() ? 1 : 1122), orginalTran).ToSafeJson();
                        }
                    }
                }
                else
                {
                    dynamic response = null;
                    Policy<dynamic>
                        .Handle<Exception>()
                        .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<List<object>>())
                        .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<List<OriginalTransResponse>>());

                    switch (response)
                    {
                        case List<OriginalTransResponse> orginalTran:
                            {
                                //dispatcherMessage.EndPointResponse = ResultOrginalTran.Set(await requestManager.GetResultMessageByRsCode(orginalTran != null && orginalTran.Any() ? 1 : 1122), orginalTran.FirstOrDefault()).ToSafeJson();
                                dispatcherMessage.EndPointResponse = ResultOrginalTran.Set(await requestManager.GetResultMessageByRsCode(orginalTran != null && orginalTran.Any() ? 1 : 1122), orginalTran).ToSafeJson();
                                break;
                            }
                        case List<object> transList:
                            {
                                dispatcherMessage.EndPointResponse = ResultTranList.Set(await requestManager.GetResultMessageByRsCode(transList != null && transList.Any() ? 1 : 1122), transList).ToSafeJson();
                                break;
                            }
                        default:
                            throw new MediatorException("NullResponse", 0);
                    }
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
