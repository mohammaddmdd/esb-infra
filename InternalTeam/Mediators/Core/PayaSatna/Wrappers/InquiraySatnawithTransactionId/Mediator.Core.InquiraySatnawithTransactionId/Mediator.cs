using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Core.InquiraySatnawithTransactionId
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (string.IsNullOrEmpty(requestItem.TransactionCode) && string.IsNullOrEmpty(requestItem.TransactionId) && string.IsNullOrEmpty(requestItem.UserReferenceNumber))
                    throw new MediatorException("Invalid Input Data", 1038);
                dispatcherMessage.SetExtraValue("CustomerNumber", requestItem.CustomerNumber);

                if (!string.IsNullOrEmpty(requestItem.UserReferenceNumber))
                    CallByRefrenceNumber(dispatcherMessage, requestItem.UserReferenceNumber);
                else
                if (!string.IsNullOrEmpty(requestItem.TransactionCode))
                    CallByTransactionCode(dispatcherMessage, requestItem.TransactionCode);
                else //if (!string.IsNullOrEmpty(requestItem.TransactionId))
                {
                    var transactionData = await requestManager.CheckTransactionIdExistanse(requestItem.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                    if (!transactionData.IsSuccess || !transactionData.IsExists)
                        CallByTransactionId(dispatcherMessage, requestItem.TransactionId);
                    else
                    {
                        var userReferenceNumber = string.Empty;
                        var trxCode = string.Empty;
                        var lastRequestTransactionId = requestItem.TransactionId;
                        if (!string.IsNullOrEmpty(transactionData.RequestTransactionId))
                            lastRequestTransactionId = transactionData.RequestTransactionId;
                        if (transactionData.Response.Body != null)
                        {
                            try
                            {
                                var jsonProperties = JObject.Parse(transactionData.Response.Body).Properties().ToList();
                                var propUserReferenceNumber = jsonProperties.SingleOrDefault(x => x.Name == "UserReferenceNumber");
                                if (propUserReferenceNumber != null)
                                    userReferenceNumber = propUserReferenceNumber.Value.ToString();
                                else
                                {
                                    var propTrxCode = jsonProperties.SingleOrDefault(x => x.Name == "TransactionCode");
                                    if (propTrxCode != null)
                                        trxCode = propTrxCode.Value.ToString();
                                }

                            }
                            catch (Exception)
                            {
                                userReferenceNumber = string.Empty;
                                trxCode = string.Empty;
                            }
                        }

                        if (!string.IsNullOrEmpty(userReferenceNumber))
                            CallByRefrenceNumber(dispatcherMessage, userReferenceNumber);
                        else if (!string.IsNullOrEmpty(trxCode))
                            CallByTransactionCode(dispatcherMessage, trxCode);
                        else
                            CallByTransactionId(dispatcherMessage, lastRequestTransactionId);
                    }
                }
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

        private void CallByTransactionId(DispatcherMessage dispatcherMessage, string transactionId)
        {
            dispatcherMessage.SetExtraValue("TransactionId", transactionId);
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetTransactionCodeFromTransactionId");
            dispatcherMessage.IsPreMediationStep = true;
        }

        private static void CallByRefrenceNumber(DispatcherMessage dispatcherMessage, string userRefrenceNumber)
        {
            var satnaInquiryModel = new
            {
                TransactionNumber = userRefrenceNumber,
                CustomerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber"),
                MaxResult = 1
            }.ToJson();

            dispatcherMessage.SetExtraValue("SatnaInquiryRequest", satnaInquiryModel);
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetSatnaTransferList");
            dispatcherMessage.IsPreMediationStep = true;
        }

        private static void CallByTransactionCode(DispatcherMessage dispatcherMessage, string transactionCode)
        {
            dispatcherMessage.SetExtraValue("CoreTransactionCode", transactionCode);
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetSatnaReferenceNumberByTransactionCode");
            dispatcherMessage.IsPreMediationStep = true;
        }
    }
}
