using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Infra.Fraud.SelfCallFinalizer
{
    public class Mediator : ISingleFlowMediator
    {
        private const string SYNTAX_ERROR = "syntax-error";
        private const string SEMANTIC_ERROR = "semantic-error";
        private const string NOTIFICATION = "notification";
        private const string PACS008 = "pacs.008";
        private const string PACS004 = "pacs.004";
        private const string PACS002 = "pacs.002";
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = ServiceBus.ApiGateway.Core.Business.Enums.HttpMethodType.Post;
                List<Fraud> fraudRequest = null;

                //PolRequests
                var isPolPacs002 = dispatcherMessage.RequestHeaders.GetValue("x-message-type")?.FirstOrDefault()?.ToLower();
                if (!string.IsNullOrWhiteSpace(isPolPacs002))
                {
                    switch (isPolPacs002)
                    {
                        //case SYNTAX_ERROR:
                        case SEMANTIC_ERROR:
                        //case PACS004:
                        case PACS002:
                            var trxId = dispatcherMessage.GetExtraValue<string>("TransactionId");
                            var iban = dispatcherMessage.GetExtraValue<string>("IBan");
                            var isRejected = dispatcherMessage.GetExtraValue<bool>("IsRejected");

                            if (string.IsNullOrWhiteSpace(trxId) || !isRejected || string.IsNullOrWhiteSpace(iban))
                            {
                                logger.LogWarning($"Fraud Trx NotValid. Pol trxId: {trxId}, isRejected: {isRejected}, iban: {iban}.");
                                dispatcherMessage.IsPreMediationStep = true;
                                return;
                            }

                            fraudRequest = new List<Fraud>() { new Fraud(dispatcherMessage.ApiOptions["FraudBusinessId"]) {
                                TRANSACTIONID = trxId,
                                TRANSACTIONTYPE = 3,
                                TRANSACTIONTYPENAME = "Pol",
                                IsDebtor = 1,
                                FailOrReverse = true,
                                DepositNumberOrIBAN = new List<string>(){ iban },
                                srcAccountNumber = iban.ToCoreHashFormat(),
                                TRANSACTIONAMOUNT = dispatcherMessage.GetExtraValue<string>("Amount").ToSafeLong()
                            }};
                            break;
                        default:
                            logger.LogInformation($"Fraud AllTrxWasSuccessFull. Pol.");
                            dispatcherMessage.IsPreMediationStep = true;
                            return;
                    }
                }
                else
                {
                    fraudRequest = dispatcherMessage.GetExtraValue<string>("FraudRequest")?.JsonDeserialize<List<Fraud>>();
                    if (fraudRequest == null || !fraudRequest.Any())
                    {
                        logger.LogWarning("Fraud requestNotfound");
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }

                    if (string.IsNullOrEmpty(dispatcherMessage.TransactionId) ||
                        dispatcherMessage.Transactions == null ||
                        !dispatcherMessage.Transactions.Any() ||
                        dispatcherMessage.Transactions.Any(a => a.RsCode != 1))
                        fraudRequest.ForEach(x =>
                        {
                            x.FailOrReverse = true;
                        });
                    else
                    {
                        logger.LogInformation($"Fraud AllTrxWasSuccessFull.");
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                }

                dispatcherMessage.SecondaryBodyBytes = fraudRequest.ToJson().ConvertToBytes();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                dispatcherMessage.IsPreMediationStep = true;
            }
        }
    }
}