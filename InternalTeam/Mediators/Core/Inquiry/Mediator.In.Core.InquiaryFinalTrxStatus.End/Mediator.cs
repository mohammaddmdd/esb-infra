using Mediator.In.Core.InquiaryFinalTrxStatus.End.Models;
using Mediator.In.Core.InquiaryFinalTrxStatus.End.Models.Responses;
using Mediator.In.Core.InquiaryFinalTrxStatus.End.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.InquiaryFinalTrxStatus.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inquiryTransactionResult = dispatcherMessage.GetExtraValue<string>("RESPONSE-Mediator.In.Core.InquiryTransaction".ToUpper());

                var btmAsyncResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.BTM.ASYNCREQUESTREPORT");
                var transactionKind = dispatcherMessage.GetExtraValue<string>("TransactionKind");
                ResultModel resultModel = null;
                AsyncRequestReportResponseModel asyncRequestReportResponseModel = null;
                if (!string.IsNullOrEmpty(inquiryTransactionResult))
                {
                    resultModel = inquiryTransactionResult.JsonDeserialize<ResultModel>();
                }
                if (!string.IsNullOrEmpty(btmAsyncResponse)) {
                    asyncRequestReportResponseModel = btmAsyncResponse.JsonDeserialize<AsyncRequestReportResponseModel>();
                }

                TransactionResultModel transactionResultModel = null;

                var finalTransactionStatus = dispatcherMessage.GetExtraValue<TransactionState>("TransactionStatus");
                var transactionModelJson = dispatcherMessage.GetExtraValue<string>(Consts.TransactionInformation);
                if (!string.IsNullOrEmpty(transactionModelJson))
                    transactionResultModel = transactionModelJson.JsonDeserialize<TransactionResultModel>();
                //else
                //{
                //    var message = await requestManager.GetResultMessageByRsCode(0);
                //    transactionResultModel = TransactionResultModel.Set(message);
                //}

                var hasStatic = dispatcherMessage.StaticValues.TryGetValue(Consts.ValidClient, out var validClient);
                bool isValidClient = hasStatic && validClient.ToSafeBool();
               
                var hasBankName = dispatcherMessage.ApiOptions.TryGetValue("BankName", out var bankName);

                dispatcherMessage.EndPointResponse = ResultModel.Set(transactionResultModel, finalTransactionStatus, isValidClient, resultModel, transactionKind, asyncRequestReportResponseModel, bankName?.ToLower());
                dispatcherMessage.ContentType = Consts.ContentType;
                dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
                {
                    {
                        "IsFromNewPaya",
                        new string[] {
                dispatcherMessage.GetExtraValue<bool>("FromNewPaya").ToSafeString()
                }
                    }
                };
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("ExceptionInFlow", exception);
                throw new MediatorException("ExceptionInFlow", 0);
            }
        }


    }
}
