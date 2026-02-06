using Microsoft.Extensions.Logging;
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
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Core.GetPayaEndToEndIdByTransactionCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var transactionCode = dispatcherMessage.GetExtraValue<string>("CoreTransactionCode");
                var requestItem = !string.IsNullOrEmpty(transactionCode)
                    ? new RequestModel {TransactionCode = transactionCode}
                    : dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();


                if (string.IsNullOrEmpty(requestItem.TransactionCode))
                    throw new MediatorException("Null Input", 1038);

                var mediatorOptions = dispatcherMessage.ApiOptions;

                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""get-endToEndId-by-transactionNumber"">
                                    <parameter key=""transactionNumber"" value=""{requestItem.TransactionCode}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                dynamic deserializedResult = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ACHCreditTransferRegistrationVO>());

                string endpointResponse;

                var fromPayaMediator = dispatcherMessage.MediatorNamespaces.Any(x => x.Contains("Mediator.TransferPayaRequest"));
                var hasInquirayPayawithTransactionId = dispatcherMessage.MediatorNamespaces.Any(x => x.Contains("Mediator.Core.InquirayPayawithTransactionId"));

                if (deserializedResult is ACHCreditTransferRegistrationVO result)
                {
                    if (result.RsCode.ToLower() == "ach_01")
                    {
                        var coreTransactionCode = dispatcherMessage.GetExtraValue<string>("CoreTransactionCode");
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        if (fromPayaMediator)
                        {
                            var transaction = dispatcherMessage.Transactions.Last();
                            var transObj = (PayaTransaction)transaction.TransactionObject;
                            long Amount = Convert.ToInt64(transObj.Amount);
                            transaction.RsCode = message.RsCode; 
                            endpointResponse = new
                            {
                                IsSuccess = true,
                                Message = message.FaMessage,
                                message.RsCode,
                                Amount,
                                RecieverFullNam = transObj.FullName,
                                DestinationIban = transObj.DestinationIBAN,
                                TransactionDate = result.RequestDateTime.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                                TransactionId = dispatcherMessage.GetExtraValue<string>("TransactionId"),
                                result.Cts.CTRequestReturnResult.EndToEndId,
                                TransactionCode = coreTransactionCode
                            }.ToJson();

                            transObj.TransactionCode = coreTransactionCode;
                            transObj.EndToEndId = result.Cts.CTRequestReturnResult.EndToEndId;
                            transObj.Message = result.ErrorMessage;
                            transObj.ErrorCode = result.RsCode;
                            transObj.IsSuccess = true;
                        }
                        else
                        {
                            endpointResponse = SetSuccessfulResult(message.FaMessage, message.RsCode, result);
                            if (dispatcherMessage.MediatorNamespaces.Any(x => x.Contains("Mediator.Core.GetPayaTransferList")))
                            {
                                var payaInquiryModel = new
                                {
                                    TransactionNumber = result.Cts.CTRequestReturnResult.EndToEndId,
                                    MaxResult = 1
                                }.ToJson();
                                dispatcherMessage.SetExtraValue("PayaInquiryRequest", payaInquiryModel);
                            }
                        }

                    }
                    else
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);
                        endpointResponse = SetUnsuccessfulResult(result.ErrorMessage, message.RsCode);
                        if (hasInquirayPayawithTransactionId)
                            dispatcherMessage.FlowState = false;
                    }
                }
                else
                {
                    var generalModel = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    endpointResponse = SetUnsuccessfulResult(generalModel.errorMessage, message.RsCode);
                    if (hasInquirayPayawithTransactionId)
                        dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }

        }

        private string SetSuccessfulResult(string message, int rsCode, ACHCreditTransferRegistrationVO item)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                item.Cts.CTRequestReturnResult.EndToEndId
            }.ToJson();
        }
        private string SetUnsuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message,
            }.ToJson();
        }
    }
}
