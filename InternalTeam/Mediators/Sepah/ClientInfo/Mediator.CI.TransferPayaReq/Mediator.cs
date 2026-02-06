using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mediator.CI.TransferPayaReq
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));

            var requestItem = new payaRequest(xmlElement);
            if (!requestItem.IsValid())
            {
                dispatcherMessage.EndPointResponse = GetBadResponseString("مقادیر وارد شده نامعتبر است");
                dispatcherMessage.FlowState = false;
                return;
            }

            if (requestItem.destinationNationalCode == "0")
                requestItem.destinationNationalCode = "";

            var sequenceNumber = xmlElement.GetXmlPropValue("sequence");
            var transactionDate = xmlElement.GetXmlPropValue("transactionDate");

            var tidResponse = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, sequenceNumber + "/" + transactionDate);
            if (!tidResponse.IsSuccess)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage);
                dispatcherMessage.FlowState = false;
                return;
            }

            var getTran = await dispatcherMessage.GetTransactionIdVer02(tidResponse.TrxId);
            if (!getTran.IsSuccess)
            {
                var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage);
                dispatcherMessage.FlowState = false;
                return;
            }

            dispatcherMessage.SetExtraValue("sequenceNumber", sequenceNumber);

            requestItem.TransactionId = getTran.RequestTransactionId;

            var transactionBillNumber = requestItem.specialNumber == "?" ? string.Empty : requestItem.specialNumber;
            var transactiondate = requestItem.transactionDate.Insert(4, "/").Insert(7, "/");
            var comment = $"انتقال وجه پایا از {requestItem.sourceIBAN} به {requestItem.destinationIBAN} به مبلغ {requestItem.transactionAmount}";

            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

            dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                    <usecase name=""register-ct-request"" transactionId=""{requestItem.TransactionId}"">
                                        <parameter key=""senderReturnDepositNumber"" value="""" type=""constant""/>
                                        <parameter key=""sourceDepositNumber"" value=""{requestItem.sourceIBAN}"" type=""constant""/>
                                        <parameter key=""customerNumber"" value="""" type=""constant""/>
                                        <parameter key=""melliCode"" value=""{requestItem.destinationNationalCode?.PadLeft(10, '0')}"" type=""constant""/>
                                        <parameter key=""receiverName"" value=""{requestItem.destinationFirstName} {requestItem.destinationLastName}"" type=""constant""/>
                                        <parameter key=""destBankCode"" value="""" type=""constant""/>
                                        <parameter key=""destIBAN"" value=""{requestItem.destinationIBAN}"" type=""constant""/>
                                        <parameter key=""dueDate"" value=""{transactiondate}"" type=""constant""/>
                                        <parameter key=""sourceTMBillNumber"" value="""" type=""constant""/>
                                        <parameter key=""amount"" value=""{requestItem.transactionAmount}"" type=""constant""/>
                                        <parameter key=""transactionChannelType"" value=""INTERNET"" type=""constant""/>
                                        <parameter key=""autoConfirmRequest"" value=""false""  type=""constant""/>
                                        <parameter key=""comment"" value=""انتقال وجه پایا"" type=""constant""/>
                                        <parameter key=""srcComment"" value=""{comment}"" type=""constant""/>
                                        <parameter key=""destComment"" value=""{comment}"" type=""constant""/>
                                        <parameter key=""address"" value=""address"" type=""constant""/>
                                        <parameter key=""phoneNumber"" value="""" type=""constant""/>
                                        <parameter key=""mobileNumber"" value="""" type=""constant""/>
                                        <parameter key=""transactionBillNumber"" value=""{transactionBillNumber}"" type=""constant""/>
                                        <parameter key=""detailType""  value=""19"" type=""constant""/>
                                    </usecase>
                                </usecases>
                            </list>";

            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;

            var payaDetail = new PayaTransaction
            {
                TransactionId = getTran.TransactionId,
                Branch = currentBranch,
                SpecialNumber = requestItem.specialNumber,
                SourceDepositNumber = requestItem.sourceIBAN,
                Amount = requestItem.transactionAmount,
                NationalCode = requestItem.destinationNationalCode?.PadLeft(10, '0'),
                FullName = requestItem.destinationFirstName + "," + requestItem.destinationLastName,
                DestAccount = requestItem.destinationIBAN,
                DestinationIBAN = requestItem.destinationIBAN,
                TransferMoneyBillNumber = transactionBillNumber,
                IsAutoVerify = true
            };

            dispatcherMessage.Transactions.Add(new Transaction<PayaTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, payaDetail, TransactionKind.Paya));
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            GeneralVO result = null;
            await Policy<GeneralVO>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async cancellationToken => result = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => result = await dispatcherMessage.EndPointResponse.XmlDeserialize<ACHCreditTransferRegistrationVO>());

            var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (PayaTransaction)transaction.TransactionObject;
            transaction.RsCode = message.RsCode;

            if (message.RsCode == 1)
            {
                var sequenceNumber = dispatcherMessage.GetExtraValue<string>("sequenceNumber");

                dispatcherMessage.EndPointResponse = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAM+ABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACV3ZWJsb2dpYy5hcHAuUGF5YVNhdG5hSG9zdEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzA3MjEuNjgAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODEwMDIuMzI5ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAnd2VibG9naWMuYXBwLlRyYW5zZmVyTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODAyMTAuNDgzAAA=</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:transferByPayaResponse xmlns:ns0=""http://ws/"">
                                 <return>
                                    <actualAmount>0</actualAmount>
                                    <availableAmount>0</availableAmount>
                                    <coreDate>{DateTime.Now.ToSepahDate()}</coreDate>
                                    <coreTime>{DateTime.Now.ToSepahTime()}</coreTime>
                                    <payaSatnaTraceNumber>{sequenceNumber}</payaSatnaTraceNumber>
                                    <traceNumber>{sequenceNumber}</traceNumber>
                                 </return>
                              </ns0:transferByPayaResponse>
                           </S:Body>
                        </S:Envelope>";

                var payaResult = (ACHCreditTransferRegistrationVO)result;
                transactionObject.TransactionCode = payaResult.transactionCode;
                transactionObject.EndToEndId = payaResult.cts.CTRequestReturnResult.endToEndId.ToString();
            }
            else
            {
                dispatcherMessage.EndPointResponse = GetBadResponseString(result.errorMessage);
                dispatcherMessage.FlowState = false;
            }
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.ErrorCode = result.rsCode;
            transactionObject.Message = result.errorMessage;
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        private static string GetBadResponseString(string message)
        {
            var datetime = DateTime.Now;
            var pc = new PersianCalendar();
            var coreDate = $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
            var coreTime = $"{pc.GetHour(datetime).ToString().PadLeft(2, '0')}{pc.GetMinute(datetime).ToString().PadLeft(2, '0')}{pc.GetSecond(datetime).ToString().PadLeft(2, '0')}";
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
            <S:Header>
            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAA</WorkContext>
            </S:Header>
            <S:Body>
            <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                     <faultcode>ns0:Server</faultcode>
                     <faultstring>entities.GateException</faultstring>
                     <detail>
                        <ns0:GateException xmlns:ns0=""http://ws/"">
                           <description/>
                           <errorCode>12012</errorCode>
                           <errorMessage>{message}</errorMessage>
                           <exceptionDate>{coreDate}</exceptionDate>
                           <exceptionTime>{coreTime}</exceptionTime>
                           <refId/>
                        </ns0:GateException>
                     </detail>
                  </ns0:Fault>
               </S:Body>
            </S:Envelope>";
        }
    }
}
