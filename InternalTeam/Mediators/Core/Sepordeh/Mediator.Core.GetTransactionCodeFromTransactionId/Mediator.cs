using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;


namespace Mediator.Core.GetTransactionCodeFromTransactionId
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var trxId = dispatcherMessage.GetExtraValue<string>("TransactionId");
                if (string.IsNullOrEmpty(trxId))
                    trxId = inputRequest.TransactionId;

                if (inputRequest.ShouldCheckTrxExistance)
                {
                    var checkTrxExistanse = await requestManager.CheckTransactionIdExistanse(trxId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                    if (checkTrxExistanse.IsSuccess)
                    {
                        if (Enum.TryParse(typeof(TransactionKind), checkTrxExistanse.Response?.TransactionKindStep, out object transactionKinds) && Enum.IsDefined(typeof(TransactionKind), transactionKinds))
                        {
                            var transactionKind = Enum.Parse<TransactionKind>(checkTrxExistanse.Response?.TransactionKindStep);
                            var requestTransactionModel = await requestManager.GetRequestTransactionId(dispatcherMessage, trxId, transactionKind);
                            trxId = !string.IsNullOrEmpty(requestTransactionModel.RequestTransactionId) ? requestTransactionModel.RequestTransactionId : trxId;
                        }
                    }
                }

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                        $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                       <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""service-transaction-inquiry"">
                                <parameter key=""transactionId"" value=""{trxId}""/>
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
                Message message;

                dynamic deserializedResult = null;

                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ServiceTransactionReturnVO>());

                var commingFromIssueDoc = dispatcherMessage.GetExtraValue<bool>("CommingFromIssueDoc");
                var fromIssueDocumentMediator = dispatcherMessage.MediatorNamespaces.Any(x => x.Contains("Mediator.Core.IssueDocument") && commingFromIssueDoc);
                string endpointResponse;
                if (deserializedResult is ServiceTransactionReturnVO result)
                {
                    if (result.RsCode.ToLower() == "ma_01")
                    {
                        message = await requestManager.GetResultMessageByRsCode(1);
                        if (fromIssueDocumentMediator && dispatcherMessage.Transactions.Any())
                        {
                            var transaction = dispatcherMessage.Transactions.Last();
                            var transObj = (IssueTransaction)transaction.TransactionObject;
                            transaction.RsCode = message.RsCode;
                            transObj.TransactionCode = result.TransactionNumber;
                            transObj.Message = result.ErrorMessage;
                            transObj.ErrorCode = result.RsCode;
                            transObj.IsSuccess = true;
                            endpointResponse = new
                            {
                                IsSuccess = true,
                                Message = message.FaMessage,
                                message.RsCode,
                                TransactionId = transaction.TransactionId,
                                Transactiondate = result.RequestDateTime.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                                TransactionCode = result.TransactionNumber,
                                DocumentNumber = (string)null
                            }.ToJson();
                           
                        }
                        else
                        {
                            endpointResponse = SetSuccessfulResult(message.FaMessage, message.RsCode, result);
                            dispatcherMessage.SetExtraValue("CoreTransactionCode", result.TransactionNumber);
                        }
                      
                    }
                    else
                    {
                        if (result.RsCode.ToLower() == "ma_04")
                        {
                            message = await requestManager.GetResultMessageByRsCode(1055);
                            result.ErrorMessage = message.FaMessage;
                        }
                        else
                            message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);
                        if (fromIssueDocumentMediator && dispatcherMessage.Transactions.Any())
                        {
                            endpointResponse = SetUnsuccessInIssueDocMode(dispatcherMessage, message, result.RsCode,result.ErrorMessage,result.RequestDateTime);
                        }
                        else
                        {
                            endpointResponse = SetUnsuccessfulResult(result.ErrorMessage, message.RsCode);
                            if ((dispatcherMessage.MediatorNamespaces.FirstOrDefault()?.ToUpper() != dispatcherMessage.GetMediatorName())
                                 && !dispatcherMessage.GetExtraValue<bool>("CommingFromInquiry"))
                                dispatcherMessage.FlowState = false;
                        }
                    
                    }
                }
                else
                {
                    var newResult = deserializedResult as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages("Core", newResult.rsCode);
                    if (fromIssueDocumentMediator && dispatcherMessage.Transactions.Any())
                    {
                        endpointResponse = SetUnsuccessInIssueDocMode(dispatcherMessage, message, newResult.rsCode,newResult.errorMessage,newResult.requestDateTime);
                    }
                    else
                    {
                        endpointResponse = SetUnsuccessfulResult(newResult.errorMessage, message.RsCode);
                        if (dispatcherMessage.MediatorNamespaces.FirstOrDefault()?.ToUpper() != dispatcherMessage.GetMediatorName()
                             && !dispatcherMessage.GetExtraValue<bool>("CommingFromInquiry"))
                            dispatcherMessage.FlowState = false;
                    }
                       
                }
                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("GetTransactionCodeFromTransactionIdEndPointResponse", dispatcherMessage.EndPointResponse);

                if (dispatcherMessage.GetExtraValue<bool>("CommingFromInquiry"))
                {
                    dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private static string SetUnsuccessInIssueDocMode(DispatcherMessage dispatcherMessage, Message message,string errorCode,string errorMessage,string requestDateTime)
        {
            string endpointResponse;
            var transaction = dispatcherMessage.Transactions.Last();
            var transObj = (IssueTransaction)transaction.TransactionObject;
            transaction.RsCode = message.RsCode;
            transObj.Message = errorMessage;
            transObj.ErrorCode = errorCode;
            transObj.IsSuccess = false;
            endpointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                message.RsCode,
                TransactionId = transaction.TransactionId,
                Transactiondate = requestDateTime.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                TransactionCode = (string)null
            }.ToJson();
            return endpointResponse;
        }

        private string SetSuccessfulResult(string message, int rsCode, ServiceTransactionReturnVO item)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                TransactionCode = item.TransactionNumber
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
