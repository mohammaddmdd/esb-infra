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
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.MediatorResults;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.CoreIntg.ReceiveInstallmentByGrantDepositNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                RequestModel requestItem = null;
                string TransactionId;
                requestItem = dispatcherMessage.BodyBytes?.ConvertToString().JsonDeserialize<RequestModel>();
                if (requestItem != null)
                {
                    var checkTran = await requestManager.CheckTransactionIdExistanse(requestItem.UID, dispatcherMessage.Client, dispatcherMessage.RequestId);
                    if (!checkTran.IsExists)
                    {
                        var getTran = await dispatcherMessage.GetTransactionIdVer02(requestItem.UID);
                        if (!getTran.IsSuccess)
                        {
                            logger.MediatorInFlowData("Failed to Generate TransactionId");
                            var mesage = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                            dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                        }
                    }

                    var message = await requestManager.GetResultMessageByRsCode(checkTran.RsCode);
                    if (!checkTran.IsSuccess && string.IsNullOrEmpty(checkTran.Response.Body))
                    {
                        logger.MediatorInFlowData("Failed to Generate TransactionId");
                        dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                    }
                    else if (!string.IsNullOrEmpty(checkTran.Response.Body))
                    {
                        var body = checkTran.Response.Body.JsonDeserialize<ResultModel>();

                        var endResultt = new EsbOldResultModel<ResultModel> { IsSuccess = true, Message = message.FaMessage, RsCode = message.RsCode, OldResultData = body };
                        dispatcherMessage.EndPointResponse = endResultt.ToJson();

                    }

                    else
                    {

                        dispatcherMessage.SetExtraValue("UID", requestItem.UID);
                        var mediatorOptions = dispatcherMessage.ApiOptions;
                        string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                        string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                        string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                        string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                        dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list version=""2"">
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                        <usecase name=""receive-installment-by-grantDepositNumber"" transactionId=""{requestItem.UID}"">
                            <parameter key=""fileNumber"" value=""{requestItem.FileNumber}""/>
                            <parameter key=""amount"" value=""{requestItem.Amount}""/>
                            <parameter key=""glEntity"" value=""{requestItem.GlEntity}""/>
                            <parameter key=""type"" value=""{requestItem.Type}""/>
                        </usecase>
                    </usecases>
                </list>";
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                        await AddTransactionAsync(dispatcherMessage, requestItem.UID, requestItem);
                    }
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
                        transaction.RsCode = message.RsCode;
                        transactionObject.ErrorCode = message?.RsCode.ToString();
                        transactionObject.Message = message?.FaMessage;
                    }
                    else
                    {
                        logger.MediatorOutFlowData($"HttpResponse Message is Not Success inside MediateOutFlow.");
                        var message = await requestManager.GetResultMessageByRsCode(805);
                        transaction.RsCode = message.RsCode;
                        transactionObject.ErrorCode = message?.RsCode.ToString();
                        transactionObject.Message = message?.FaMessage;
                    }
                    transactionObject.IsSuccess = false;
                    dispatcherMessage.ReverseActivation = true;
                }
                else
                {
                    if (dispatcherMessage.IsSuccessStatusCode)
                    {
                        dynamic serializedResult = null;

                        await Policy<dynamic>
                          .Handle<InvalidOperationException>()
                          .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                          .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                        var resultMessage = string.Empty;
                        int rsCode;
                        string uid = dispatcherMessage.GetExtraValue<string>("UID");
                        switch (serializedResult)
                        {
                            case ResponseModel response:
                                {
                                    rsCode = await requestManager.MapRSCodeCoreToEdgham(ValidRsCode(response.SearchLoanFileVO?.RsCode));
                                    var message = await requestManager.GetResultMessageByRsCode(1);
                                    response.SearchLoanFileVO.ErrorMessage = rsCode == 1 ? message.FaMessage : response.SearchLoanFileVO.ErrorMessage;
                                    if (rsCode == 1)
                                    {
                                        resultMessage = ResultModel.Set(rsCode, uid, response.SearchLoanFileVO.TransactionCode, response.SearchLoanFileVO.ErrorMessage).ToJson();
                                        transactionObject.IsSuccess = true;
                                    }
                                    else
                                    {
                                        resultMessage = ResultModel.Set(rsCode, uid, "", response.SearchLoanFileVO.ErrorMessage).ToJson();
                                    }
                                    transactionObject.TransactionCode = response.SearchLoanFileVO.TransactionCode;
                                    transaction.RsCode = rsCode;
                                    transactionObject.ErrorCode = response.SearchLoanFileVO?.RsCode;
                                    transactionObject.Message = response.SearchLoanFileVO?.ErrorMessage;
                                    break;
                                }
                            case GeneralVO generalMolde:
                                {
                                    rsCode = await requestManager.MapRSCodeCoreToEdgham(ValidRsCode(generalMolde.RsCode));
                                    var message = await requestManager.GetResultMessageByRsCode(1);
                                    generalMolde.ErrorMessage = rsCode == 1 ? message.FaMessage : generalMolde.ErrorMessage;
                                    resultMessage = resultMessage = ResultModel.Set(rsCode, uid, "", generalMolde.ErrorMessage).ToJson();
                                    transactionObject.IsSuccess = false;
                                    transaction.RsCode = rsCode;
                                    transactionObject.ErrorCode = generalMolde?.RsCode;
                                    transactionObject.Message = generalMolde?.ErrorMessage;
                                    break;
                                }
                            default:
                                {
                                    Message message = await requestManager.GetResultMessageByRsCode(0);
                                    transactionObject.IsSuccess = false;
                                    transaction.RsCode = message.RsCode;
                                    transactionObject.ErrorCode = message?.RsCode.ToString();
                                    transactionObject.Message = message?.FaMessage;
                                    break;
                                }
                        }
                        dispatcherMessage.EndPointResponse = resultMessage;
                    }
                    else
                    {
                        logger.MediatorOutFlowData($"SuccessStatusCode Message is false in MediateOutFlow.");
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        transactionObject.IsSuccess = false;
                        transaction.RsCode = message.RsCode;
                        transactionObject.ErrorCode = message?.RsCode.ToString();
                        transactionObject.Message = message?.FaMessage;
                        dispatcherMessage.ReverseActivation = true;
                    }
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
        #region Private Method      
        private static string ValidRsCode(string rsCode)
        {
            var result = string.Empty;
            if (new[] { "LO_01", "LO_517" }.Contains(rsCode))
                result = rsCode;
            return result;
        }
        private async Task AddTransactionAsync(IDispatcherMessage dispatcherMessage, string transactionId, RequestModel requestModel)
        {
            var transactionObj = new InstallmentPaymentTransaction
            {
                TransactionId = transactionId,
                Amount = requestModel.Amount,
                FileNumber = requestModel.FileNumber,
                Type = requestModel.Type,
                SourceAccount = requestModel.GlEntity
            };
            var transaction = new Transaction<InstallmentPaymentTransaction>(transactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.IntegrationInstallmentPayment);
            dispatcherMessage.Transactions.Add(transaction);
        }

        #endregion
    }
}
