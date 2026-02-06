using Mediator.In.Edgham.Ansar.InstallmentPayment.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

namespace Mediator.In.Edgham.Ansar.InstallmentPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var IssueDocumentEndPointResponse = dispatcherMessage.GetExtraValue<string>("IssueDocumentEndPointResponse");
                if (!string.IsNullOrEmpty(IssueDocumentEndPointResponse))
                {
                    var IssueDocumentEndPointResponseModel = IssueDocumentEndPointResponse.JsonDeserialize<IssueDocumentResponse>();
                    if (!IssueDocumentEndPointResponseModel.IsSuccess)
                    {
                        dispatcherMessage.FlowState = false;
                        dispatcherMessage.EndPointResponse = IssueDocumentEndPointResponseModel.ToJson();
                        return;
                    }
                }
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.SetExtraValue("ContractNumber", requestModel.ContractNumber);
                dispatcherMessage.SetExtraValue("Amount", requestModel.Amount);
                dispatcherMessage.SetExtraValue("SourceDepositNumber", requestModel.SourceDepositNumber);
                GenerateYaghoutRequest(dispatcherMessage, requestModel);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                await AddTransactionAsync(dispatcherMessage, requestModel);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var transaction = dispatcherMessage.Transactions.Last();
                var coreDocumentNumber = dispatcherMessage.GetExtraValue<string>("DocumentNumber");

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);

                    Message message = await requestManager.GetResultMessageByRsCode(1);

                    var IssueDocumentEndPointResponseModel = dispatcherMessage.GetExtraValue<string>("IssueDocumentEndPointResponse").JsonDeserialize<IssueDocumentResponse>();
                    IssueDocumentEndPointResponseModel.DocumentNumber = coreDocumentNumber;
                    dispatcherMessage.EndPointResponse = IssueDocumentEndPointResponseModel.ToJson();
                    var appliedAmountXml = xmlDoc.GetElementsByTagName("appliedAmount");
                    var appliedAmount = appliedAmountXml?.Item(0)?.InnerText;

                    var documentNumberXml = xmlDoc.GetElementsByTagName("documentNumber");
                    var documentNumber = documentNumberXml?.Item(0)?.InnerText;

                    CompleteTransaction(transaction, message.RsCode, message.FaMessage, appliedAmount, documentNumber);
                    await ExtendSessionCacheTime(dispatcherMessage, cacheService);
                }
                else
                {
                    if (!string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    {
                        XmlDocument xmlDoc = new XmlDocument();
                        xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
                        var reverseListString = dispatcherMessage.ApiOptions["YaghoutReverseErrorList"];
                        string[] ansarReverseList = null;
                        if (!string.IsNullOrEmpty(reverseListString))
                            ansarReverseList = reverseListString.ToLower()?.Split(',');

                        var faultStringXml = xmlDoc.GetElementsByTagName("faultstring");
                        var faultString = faultStringXml?.Item(0)?.InnerText;

                        if (ansarReverseList.Contains(faultString.ToLower()))
                        {
                            var message = await requestManager.GetResultMessageByRsCode(0);
                            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                            dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.RsCode, message.FaMessage);
                            CompleteTransaction(transaction, message.RsCode, faultString, modelRsCode: faultString);
                            var issueDocTransaction = dispatcherMessage.Transactions.FirstOrDefault();
                           
                            var tranObject = new ReverseTransactionModel
                            {
                                EsbRequestZone = dispatcherMessage.RequestResponse.EsbRequestZone,
                                RequestUrl = dispatcherMessage.RequestResponse.RequestUrl,
                                ModuleId = dispatcherMessage.RequestResponse.Module.Id,
                                ModuleApiId = dispatcherMessage.RequestResponse.Module.RequestModuleApi.Id
                            };

                            var reverseTransaction = new Transaction<ReverseTransactionModel>(issueDocTransaction.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Reverse);
                            dispatcherMessage.Transactions.Add(reverseTransaction);
                        }
                        else
                        {
                            dispatcherMessage.Irreversible = true;
                            var message = await requestManager.GetResultMessageByRsCode(1);
                            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
                            CompleteTransaction(transaction, message.RsCode, message.FaMessage, modelRsCode: faultString);
                            var IssueDocumentEndPointResponseModel = dispatcherMessage.GetExtraValue<string>("IssueDocumentEndPointResponse").JsonDeserialize<IssueDocumentResponse>();
                            IssueDocumentEndPointResponseModel.DocumentNumber = coreDocumentNumber;

                            dispatcherMessage.EndPointResponse = IssueDocumentEndPointResponseModel.ToJson();
                        }
                        var expireSessionErrorStr = dispatcherMessage.ApiOptions["YaghoutExpireSessionErrorList"];
                        if (string.IsNullOrEmpty(expireSessionErrorStr))
                            expireSessionErrorStr = "webserviceexception,invalidsessionwsexception";

                        if (expireSessionErrorStr.ToLower().Split(',').Contains(faultString.ToLower()))
                        {
                            var redisKey = dispatcherMessage.GetExtraValue<string>("RedisKey");
                            await cacheService.DeleteKey(redisKey);
                        }
                        else
                            await ExtendSessionCacheTime(dispatcherMessage, cacheService);

                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        var contractNumber = dispatcherMessage.GetExtraValue<string>("ContractNumber");
                        var amount = dispatcherMessage.GetExtraValue<string>("Amount");
                        var depositNumber = dispatcherMessage.GetExtraValue<string>("SourceDepositNumber");
                        var faMessage = $@"مشتری گرامی، مبلغ {amount} ریال از سپرده {depositNumber} به منظور پرداخت اقساط تسهیلات {contractNumber} کسر گردید و ظرف مدت 72 ساعت تسویه خواهد شد. در صورت عدم تسویه اقساط یا عدم عودت مبلغ به سپرده در مدت یاد شده، لطفاً به یکی از شعب بانک سپه مراجعه نمائید.";
                        dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.RsCode, faMessage);
                        dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
                        CompleteTransaction(transaction, message.RsCode, faMessage, modelRsCode: "Timeout From Yaghout");
                    }
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        #region Private Methods
        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, RequestModel request)
        {
            var transactionModel = await dispatcherMessage.GetTransactionIdVer02(request.TransactionId);
            if (!transactionModel.IsSuccess)
                throw new MediatorException("Check input TrxId or BTM", transactionModel.RsCode);

            var transactionObj = new InstallmentPaymentTransaction
            {
                TransactionId = request.TransactionId,
                TrackerId = request.TrackerId.ToString(),
                ContractNumber = request.ContractNumber,
                Amount = long.Parse(request.Amount),
                SourceAccount = request.SourceDepositNumber,
            };
            var transaction = new Transaction<InstallmentPaymentTransaction>(request.TransactionId, dispatcherMessage.ClientId, transactionObj, dispatcherMessage.GetExtraValue<TransactionKind>("TransactionKind"));
            dispatcherMessage.Transactions.Add(transaction);
        }
        private static async Task ExtendSessionCacheTime(DispatcherMessage dispatcherMessage, IBackendCacheService cacheService)
        {
            var initialSessionDateTime = dispatcherMessage.GetExtraValue<DateTime?>("SessionInitialDateTime");
            if (initialSessionDateTime != null)
            {
                var totalSessionIdExpiration = dispatcherMessage.ApiOptions["YaghoutTotalSessionIdExpiration"];
                double totalExpiration = default;
                if (!string.IsNullOrEmpty(totalSessionIdExpiration))
                    totalExpiration = double.Parse(totalSessionIdExpiration);
                if (initialSessionDateTime.Value.AddMilliseconds(totalExpiration) > DateTime.Now)
                {
                    var sessionId = dispatcherMessage.GetExtraValue<string>("SessionId");
                    var redisKey = dispatcherMessage.GetExtraValue<string>("RedisKey");

                    var expiry = dispatcherMessage.ApiOptions["YaghoutCacheExpireDate"];
                    await cacheService.SetAsync(redisKey, new { SessionId = sessionId, InitialDateTime = DateTime.Now }.ToJson(),
                       TimeSpan.FromMilliseconds(double.Parse(expiry)));
                }
            }
        }
        private static void GenerateYaghoutRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var sessionId = dispatcherMessage.GetExtraValue<string>("SessionId");
            var additionalDescription = $@"سپرده {requestModel.SourceDepositNumber}";
            Regex regex = new Regex(@"[/\\-]");
            var contractNumber = regex.Replace(requestModel.ContractNumber, ".");
            dispatcherMessage.SecondaryBodyBytes = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ser=""http://service.yaghut.modern.tosan.com/"">
<soapenv:Header/>
<soapenv:Body>
    <ser:payLoan>
    <!--Optional:-->
        <context>
            <!--Zero or more repetitions:-->
            <data>
                <!--Optional:-->
                <key>SESSIONID</key>
                <!--Optional:-->
                <value>{sessionId}</value>
            </data>
            <data>
                <!--Optional:-->
                <key>TRACKER_ID</key>
                <!--Optional:-->
                <value>{requestModel.TrackerId}</value>
            </data>
        </context>
        <!--Optional:-->
        <request>
            <!--Optional:-->
            <additionalDescription>{additionalDescription}</additionalDescription>
            <amount>{requestModel.Amount}</amount>
            <!--Optional:-->
            <cif>{dispatcherMessage.GetExtraValue<string>("YaghoutCustomerNumber")}</cif>
            <!--Optional:-->
            <customDepositNumber>{dispatcherMessage.GetExtraValue<string>("YaghoutCustomerDepositNumber")}</customDepositNumber>
            <loanNumber>{contractNumber}</loanNumber>
            <paymentMethod>CUSTOM_DEPOSIT</paymentMethod>
        </request>
    </ser:payLoan>
</soapenv:Body>
</soapenv:Envelope>".ConvertToBytes();
        }

        private void CompleteTransaction(Transaction transaction, int rsCode, string message, string appliedAmount = null, string documentNumber = null, string modelRsCode = null)
        {
            transaction.RsCode = rsCode;
            var transactionObject = (InstallmentPaymentTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = rsCode == 1;
            transactionObject.Message = message;
            transactionObject.ErrorCode = (!string.IsNullOrEmpty(modelRsCode) && modelRsCode?.Length >= 50) ? $"{modelRsCode.Substring(0, 46)}..." : modelRsCode;
            if (appliedAmount != null)
                transactionObject.Amount = long.Parse(appliedAmount);

            transactionObject.DocumentNumber = documentNumber;
        }
        #endregion
    }
}