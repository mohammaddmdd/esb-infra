using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.CoreIntg.UnreceiveInstallmentByTransactionId
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        { 
            try
            {
                RequestModel requestItem = null;
                requestItem = await dispatcherMessage.DeserializeBody<RequestModel>();
                if (requestItem != null)
                {
                    var mediatorOptions = dispatcherMessage.ApiOptions;
                    var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                    var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                    var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                    var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list version=""2"">
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                        <usecase name=""unreceive-installment-by-transactionId"">
                            <parameter key=""fileNumber"" value=""{requestItem.FileNumber}""/>
                            <parameter key=""transactionId"" value=""{requestItem.TransactionId}""/>
                        </usecase>
                    </usecases>
                </list>";

                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    await AddTransactionAsync(dispatcherMessage, requestItem.TransactionId, requestItem);
                }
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
                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (InstallmentPaymentTransaction)transaction.TransactionObject;

                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    if (HttpStatusCode.RequestTimeout == dispatcherMessage.StatusCode)
                    {
                        logger.MediatorOutFlowData($"HttpResponse Message is Time Out inside MediateOutFlow.");
                        var message = await requestManager.GetResultMessageByRsCode(804);
                        transactionObject.Message = message.FaMessage;
                        transactionObject.ErrorCode = message.RsCode.ToString();
                        transaction.RsCode = message.RsCode;
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(805);
                        logger.MediatorOutFlowData($"HttpResponse Message is Not Success inside MediateOutFlow.");
                        transactionObject.Message = message.FaMessage;
                        transactionObject.ErrorCode = message.RsCode.ToString();
                        transaction.RsCode = message.RsCode;
                    }
                    dispatcherMessage.ReverseActivation = true;
                }
                else
                {
                    dynamic serializedResult = null;
                    int rsCode = 0;
                    await Policy<dynamic>
                      .Handle<InvalidOperationException>()
                      .FallbackAsync(async cancellationToken => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                      .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>());

                    switch (serializedResult)
                    {
                        case Response result:
                            {
                                rsCode = await requestManager.MapRSCodeCoreToEdgham(ValidRsCode(result.SearchLoanFileVO?.RsCode));
                                dispatcherMessage.EndPointResponse = new
                                {
                                    IsSuccess = rsCode == 1,
                                    Message = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : result?.SearchLoanFileVO?.ErrorMessage,
                                    RsCode = rsCode
                                }.ToJson();
                                transactionObject.Message = result.SearchLoanFileVO?.ErrorMessage;
                                transactionObject.ErrorCode = result.SearchLoanFileVO?.RsCode;
                                transactionObject.TransactionCode = result.SearchLoanFileVO?.TransactionCode;
                                transactionObject.IsSuccess = rsCode == 1;

                                break;
                            }
                        case GeneralVO go:
                            {
                                rsCode = await requestManager.MapRSCodeCoreToEdgham(ValidRsCode(go.RsCode));
                                dispatcherMessage.EndPointResponse = new
                                {
                                    IsSuccess = rsCode == 1,
                                    Message = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : go.ErrorMessage,
                                    RsCode = rsCode
                                }.ToJson();

                                transactionObject.Message = go.ErrorMessage;
                                transactionObject.ErrorCode = go.RsCode;
                                transactionObject.IsSuccess = rsCode == 1;

                                break;
                            }
                        default:
                            {
                                var message = await requestManager.GetResultMessageByRsCode(0);
                                transactionObject.Message = message.FaMessage;
                                transactionObject.ErrorCode = message.RsCode.ToString();
                                break;
                            }
                    }
                    transaction.RsCode = rsCode;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
        private static string ValidRsCode(string rsCode)
        {
            var result = string.Empty;
            if (new[] { "LO_01", "LO_517", "LO_1892" }.Contains(rsCode))
                result = rsCode;
            return result;
        }
        private async Task AddTransactionAsync(IDispatcherMessage dispatcherMessage, string transactionId, RequestModel requestModel)
        {

            var transactionObj = new InstallmentPaymentTransaction
            {
                TransactionId = transactionId,
                FileNumber = requestModel.FileNumber,
            };
            var transaction = new Transaction<InstallmentPaymentTransaction>(transactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.IntegrationInstallmentPaymentReverse);
            dispatcherMessage.Transactions.Add(transaction);
        }
    }
}
