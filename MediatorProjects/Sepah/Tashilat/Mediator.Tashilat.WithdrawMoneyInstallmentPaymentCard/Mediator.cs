using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Xml.Linq;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Tashilat.WithdrawMoneyInstallmentPaymentCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var requeststr = dispatcherMessage.GetExtraValue<string>(dispatcherMessage.GetMediatorName());
                var requestObject = string.IsNullOrWhiteSpace(requeststr) ?
                    requestContent.JsonDeserialize<NotificationRequestModel>().Body.JsonDeserialize<RequestData>() :
                    requeststr.JsonDeserialize<RequestData>();
                dispatcherMessage.SetExtraValue("RequestObject", requestObject);

                if (!string.IsNullOrWhiteSpace(requeststr))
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
                    AddExtraDataToIssueDocTransaction(dispatcherMessage);
                }

                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                string sepahUsername = mediatorOptions["SepahUsername"];
                string sepahPassword = mediatorOptions["SepahPassword"];
                string gateIndex = mediatorOptions["SepahGateIndex"];
                string gateType = mediatorOptions["SepahGateType"];
                var sendingXml =
                $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ws=""http://ws/"">
                       <soapenv:Header/>
                          <soapenv:Body>
                             <ws:withdrawMoneyInstallmentPaymentCard>
                               <!--Optional:-->
                               <clientInfo>
                                  <gateIndex>{gateIndex}</gateIndex>
                                  <!--Optional:-->
                                  <gateType>{gateType}</gateType>
                                  <sequence>{(await cacheService.GetSequenceNumber()).ToString().PadLeft(8, '0')}</sequence>
                                  <!--Optional:-->
                                  <userCredentials>
                                     <!--Optional:-->
                                     <userName>{sepahUsername}</userName>
                                     <!--Optional:-->
                                     <userPassword>{sepahPassword}</userPassword>
                                  </userCredentials>
                               </clientInfo>
                                <branchCode>{requestObject.BranchCode}</branchCode>
                                <contractNum>{requestObject.ContractNumber}</contractNum>     
                                <numberOfInstallmentPaid>{requestObject.InstallmentCount}</numberOfInstallmentPaid>
                                <totalAmountPaid>{requestObject.Amount}</totalAmountPaid>
                          </ws:withdrawMoneyInstallmentPaymentCard>
                          </soapenv:Body>
                    </soapenv:Envelope>";

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.EndPointModel.MethodName = "";
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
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
            //var gateExceptionError  = @"<?xml version='1.0' encoding='UTF-8'?><S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/""><S:Header><WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHZABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDIxLjYyNQAjd2VibG9naWMuYXBwLkNyZWRpdHNIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk5MDQxOS41MTYALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5OTA2MDQuNDA3ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5ODEwMDEuODMAJndlYmxvZ2ljLmFwcC5DcmVkaXRzTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5OTA3MjguMjc4AAA=</WorkContext></S:Header><S:Body><ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/""><faultcode>ns0:Server</faultcode><faultstring>entities.GateException</faultstring><detail><ns0:GateException xmlns:ns0=""http://ws/""><description>not found in contract</description><errorCode>13003</errorCode><errorMessage>اطلاعات مورد نظر دارای سابقه نمی باشد</errorMessage><exceptionDate>13990826</exceptionDate><exceptionTime>121614902</exceptionTime><refId/></ns0:GateException></detail></ns0:Fault></S:Body></S:Envelope>";
            //var successResponse = @"<?xml version='1.0' encoding='UTF-8'?><S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/""><S:Header><WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHZABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDIxLjYyNQAjd2VibG9naWMuYXBwLkNyZWRpdHNIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk5MDQxOS41MTYALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5OTA2MDQuNDA3ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5ODEwMDEuODMAJndlYmxvZ2ljLmFwcC5DcmVkaXRzTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5OTA3MjguMjc4AAA=</WorkContext></S:Header><S:Body><ns0:withdrawMoneyInstallmentPaymentCardResponse xmlns:ns0=""http://ws/""><return><amountOfDeferredInstallments>0</amountOfDeferredInstallments><amountOfProfitDiscounts>0</amountOfProfitDiscounts><balanceDebtOfPenalty>0</balanceDebtOfPenalty><balanceDebtOfPrincipal>0</balanceDebtOfPrincipal><balanceDebtOfProfit>0</balanceDebtOfProfit><branchCodeRecipientInstallment>545</branchCodeRecipientInstallment><contractAccountNumber>545300980305</contractAccountNumber><contractNumber>179823025</contractNumber><contractType>FOROUSH_AGHSATI_MASHIN_ALAAT</contractType><customerName></customerName><delayPenaltyAmount>0</delayPenaltyAmount><ducumentNumber>150150</ducumentNumber><governmentShareProfit>0</governmentShareProfit><installmentNotFullGetTo>0</installmentNotFullGetTo><installmentNumberFrom>15</installmentNumberFrom><installmentNumberTo>15</installmentNumberTo><loanAmount>0</loanAmount><loanType>0</loanType><maturityDateOfFirstUnpaidInstallment>0</maturityDateOfFirstUnpaidInstallment><minimumDelayPenaltyAmount>0</minimumDelayPenaltyAmount><numberOfDeferredInstallments>0</numberOfDeferredInstallments><numberOfPaymentInstallments>0</numberOfPaymentInstallments><numberOfTotalInstallments>0</numberOfTotalInstallments><principalAmount>0</principalAmount><profitAmount>0</profitAmount><totalAmountReceived>0</totalAmountReceived><totalPayments>200000</totalPayments></return></ns0:withdrawMoneyInstallmentPaymentCardResponse></S:Body></S:Envelope>";
            //var errorMessageListError = @"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/""><S:Header><WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALOABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3ACd3ZWJsb2dpYy5hcHAuVHJhbnNmZXJNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC40ODMAHHdlYmxvZ2ljLmFwcC5CQ01TQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk2MTAxNi4yMzgAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTgxMDE4LjMwMDAAAA==</WorkContext></S:Header><S:Body><ns0:withdrawMoneyInstallmentPaymentCardResponse xmlns:ns0=""http://ws/""><return><errorMessageList><description>کد نوع حساب (null) معتبر نمی باشد</description><errorCode>INVALID_PARAMETER_ACCOUNT_TYPE</errorCode></errorMessageList></return></ns0:withdrawMoneyInstallmentPaymentCardResponse></S:Body></S:Envelope>";

            try
            {
                if (dispatcherMessage.EndPointResponse == "")
                {
                    var message = await requestManager.GetResultMessageByRsCode(1702);
                    await SetResponse(dispatcherMessage, requestManager, 1702);
                    await SetNotificationResponse(dispatcherMessage, requestManager);
                }
                else
                {
                    XDocument doc = XDocument.Parse(dispatcherMessage.EndPointResponse);
                    XNamespace ns = "http://ws/";
                    XElement response = doc.Descendants(ns + "withdrawMoneyInstallmentPaymentCardResponse").FirstOrDefault();

                    await SetResponse(dispatcherMessage, requestManager);

                    if (response != null)
                    {
                        var returnNode = response.FirstNode;
                        var xElement = XElement.Parse(returnNode.ToString());
                        var errorlist = xElement.Element("errorMessageList");
                        if (errorlist != null)
                        {
                            var errorDescription = errorlist.Element("description").Value;
                            await SetNotificationResponse(dispatcherMessage, requestManager, errorDescription);
                        }
                    }
                    else
                    {
                        XElement errorResponse = doc.Descendants(ns + "GateException").FirstOrDefault();
                        if (errorResponse != null)
                        {
                            string errorlist = errorResponse.Element("errorMessage")?.Value;
                            await SetNotificationResponse(dispatcherMessage, requestManager, errorlist);
                        }
                        else
                            await SetNotificationResponse(dispatcherMessage, requestManager);
                    }
                }
            }
            catch
            {
                await SetResponse(dispatcherMessage, requestManager);
                await SetNotificationResponse(dispatcherMessage, requestManager);
            }

            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            dispatcherMessage.ContentType = "application/json";
        }

        private async Task SetNotificationResponse(IDispatcherMessage dispatcherMessage, IRequestManager requestManager, string errorMessage = "")
        {
            var isCalledFromNotification = string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>(dispatcherMessage.GetMediatorName()));

            if (!isCalledFromNotification)
            {
                var transactionId = dispatcherMessage.GetExtraValue<string>("TId");
                var requestModel = dispatcherMessage.GetExtraValue<RequestData>("RequestObject");
                var transactionObj = new NotifTransaction
                {
                    Id = transactionId,
                    Body = requestModel.ToJson(),
                    NotifKind = NotificationKind.TashilatInstallmentPaymentCard,
                    RetryCount = 0
                };
                var notifObject = new Transaction<NotifTransaction>(transactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Notification)
                {
                    RsCode = 1
                };
                dispatcherMessage.Transactions.Add(notifObject);
            }
            else
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = string.IsNullOrEmpty(errorMessage) ? message.FaMessage : errorMessage

                }.ToJson();
            }
        }
        private async Task SetResponse(IDispatcherMessage dispatcher, IRequestManager requestManager, int rsCode = 1)
        {
            var message = await requestManager.GetResultMessageByRsCode(rsCode);
            if (dispatcher.RequestHeaders.ContainsKey("IsFromProxy"))
            {
                var transactionCode = dispatcher.GetExtraValue<string>("TransactionCode");
                dispatcher.EndPointResponse = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage,
                    TransactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " - " + DateTime.Now.ToString("hh:mm:ss"),
                    DocumentNumber = dispatcher.GetExtraValue<string>("DocumentNumber"),
                    TransactionCode = transactionCode
                }.ToJson();
            }
            else
                dispatcher.EndPointResponse = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage,
                    TransactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " - " + DateTime.Now.ToString("hh:mm:ss"),
                    DocumentNumber = dispatcher.GetExtraValue<string>("DocumentNumber")
                }.ToJson();
        }
        private void AddExtraDataToIssueDocTransaction(DispatcherMessage dispatcherMessage)
        {
            var contractNumber = dispatcherMessage.GetExtraValue<string>("ContractNumber");
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.ExtraData = new { ContractNumber = contractNumber }.ToJson();
            dispatcherMessage.SetExtraValue("TId", transaction.TransactionId);

        }
    }
}