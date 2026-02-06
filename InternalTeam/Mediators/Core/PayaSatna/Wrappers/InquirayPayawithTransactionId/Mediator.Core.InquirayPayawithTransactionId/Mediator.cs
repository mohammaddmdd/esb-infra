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

namespace Mediator.Core.InquirayPayawithTransactionId
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (string.IsNullOrEmpty(requestItem.TransactionCode) && string.IsNullOrEmpty(requestItem.TransactionId) && string.IsNullOrEmpty(requestItem.EndToEndId))
                    throw new MediatorException("Invalid Input Data", 1038);

                if (!string.IsNullOrEmpty(requestItem.EndToEndId))
                    CallByEndToEndId(dispatcherMessage, requestItem.EndToEndId);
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
                        var endToEndId = string.Empty;
                        var trxCode = string.Empty;
                        var lastRequestTransactionId = requestItem.TransactionId;
                        if (!string.IsNullOrEmpty(transactionData.RequestTransactionId))
                            lastRequestTransactionId = transactionData.RequestTransactionId;
                        try
                        {
                            if (transactionData.Response.Body != null)
                            {
                                var jsonProperties = JObject.Parse(transactionData.Response.Body).Properties().ToList();
                                var propEndToEndIdr = jsonProperties.SingleOrDefault(x => x.Name == "EndToEndId");
                                if (propEndToEndIdr != null)
                                    endToEndId = propEndToEndIdr.Value.ToString();
                                else
                                {
                                    var propTrxCode = jsonProperties.SingleOrDefault(x => x.Name == "TransactionCode");
                                    if (propTrxCode != null)
                                        trxCode = propTrxCode.Value.ToString();
                                }
                            }

                        }
                        catch (Exception)
                        {
                            endToEndId = string.Empty;
                            trxCode = string.Empty;
                        }
  
                        if (!string.IsNullOrEmpty(endToEndId))
                            CallByEndToEndId(dispatcherMessage, endToEndId);
                        else if(!string.IsNullOrEmpty(trxCode))
                            CallByTransactionCode(dispatcherMessage,trxCode);
                        else
                            CallByTransactionId(dispatcherMessage, lastRequestTransactionId);
                    }
                }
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

        private void CallByTransactionId(DispatcherMessage dispatcherMessage, string transactionId)
        {
            dispatcherMessage.SetExtraValue("TransactionId", transactionId);
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetTransactionCodeFromTransactionId");
            dispatcherMessage.IsPreMediationStep = true;
        }

        private static void CallByEndToEndId(DispatcherMessage dispatcherMessage, string endToEndId)
        {
            var payaInquiryModel = new
            {
                TransactionNumber = endToEndId,
                MaxResult = 1
            }.ToJson();

            dispatcherMessage.SetExtraValue("PayaInquiryRequest", payaInquiryModel);
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetPayaTransferList");
            dispatcherMessage.IsPreMediationStep = true;
        }

        private static void CallByTransactionCode(DispatcherMessage dispatcherMessage, string transactionCode)
        {
            dispatcherMessage.SetExtraValue("CoreTransactionCode", transactionCode);
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetPayaEndToEndIdByTransactionCode");
            dispatcherMessage.IsPreMediationStep = true;
        }
    }
}
