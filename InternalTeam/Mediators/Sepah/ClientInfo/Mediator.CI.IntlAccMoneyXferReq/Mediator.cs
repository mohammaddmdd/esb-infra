using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Polly;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Xml.Linq;
using System.IO;
using System.Globalization;
using System.Text;

namespace Mediator.CI.IntlAccMoneyXferReq
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {            
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
            var requestItem = new internalMoneyTransferRequest(xmlElement);
            if (!requestItem.IsValid())
            {
                dispatcherMessage.EndPointResponse = ErrorMessage("مقادیر وارد شده نامعتبر است");
                dispatcherMessage.FlowState = false;
                return;
            }
            
            var sequenceNumber = xmlElement.GetXmlPropValue("sequence");
            var transactionDate = xmlElement.GetXmlPropValue("transactionDate");

            var tidResponse = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, sequenceNumber + "/" + transactionDate);
            if (!tidResponse.IsSuccess)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = ErrorMessage(message.FaMessage);
                dispatcherMessage.FlowState = false;
                return;
            }

            var getTran = await dispatcherMessage.GetTransactionIdVer02(tidResponse.TrxId);
            if (!getTran.IsSuccess)
            {
                var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                dispatcherMessage.EndPointResponse = ErrorMessage(message.FaMessage);
                dispatcherMessage.FlowState = false;
                return;
            }

            dispatcherMessage.SetExtraValue("sequenceNumber", sequenceNumber);

            var transferMoneyBillNumber = await requestManager.GetBillSerialNumber("", "", requestItem.transactionAmount.Value);

            var comment = $"انتقال وجه به مبلغ {requestItem.transactionAmount} ریال از {requestItem.sourceIBAN.GetDocumentType().faName} {requestItem.destinationIBAN} به {requestItem.destinationIBAN.GetDocumentType().faName} {requestItem.destinationIBAN}";
            string sourceComment;
            var destComment = sourceComment = comment;

            if (!string.IsNullOrWhiteSpace(requestItem.optionalDescription))
                sourceComment += $" - {requestItem.optionalDescription}";

            if (!string.IsNullOrWhiteSpace(requestItem.optionalDescription))
                destComment += $" - {requestItem.optionalDescription}";

            var secondaryBillSerialNumber = string.IsNullOrWhiteSpace(requestItem.specialNumber) || requestItem.specialNumber == "?" ? transferMoneyBillNumber.secondaryBillSerialNumber : requestItem.specialNumber;

            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

            dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"
                <list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                        <usecase name=""special-issue-document"" subsystem=""deposit"" pattern=""special-issue-document.txt"" transactionId=""{getTran.RequestTransactionId}"">
                            <request no=""1"">
                                <parameter key=""UID"" value=""{getTran.RequestTransactionId}"" type=""constant""/>       
                                <parameter key=""comment"" value=""سند انتقال وجه"" type=""constant""/>
                                <parameter key=""documentExtraInfo"" value="""" type=""constant""/>
                                <parameter key=""branchCode"" value=""{currentBranch}"" type=""constant""/>
                                <parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR'"" type=""query""/>
                                <parameter key=""transferMoneyBillNumber"" value=""*{requestItem.specialNumber}"" type=""constant""/>
                                <parameter key=""item"" value=""{requestItem.sourceIBAN.GetDocumentType().docType},{requestItem.sourceIBAN},true,{requestItem.transactionAmount}#{requestItem.destinationIBAN.GetDocumentType().docType},{requestItem.destinationIBAN},false,{requestItem.transactionAmount}"" type=""constant""/>
                                <parameter key=""itemComment"" value=""{sourceComment}#{destComment}"" type=""constant""/>
                                <parameter key=""documentItemExtraInfo"" value=""{DocumentItemExtraInfo(secondaryBillSerialNumber)}"" type=""constant""/>
                            </request>
                        </usecase>
                    </usecases>
                </list>";

            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;            

            var issueTransaction = new IssueTransaction
            {
                Amount = requestItem.transactionAmount.Value,
                Branch = currentBranch,
                IsSuccess = false,
                SrcAccNo = requestItem.sourceIBAN,
                SecondaryBillSerialNumber = transferMoneyBillNumber.secondaryBillSerialNumber,
                TransactionId = getTran.TransactionId,
                ClientId = dispatcherMessage.ClientId,
                BillSerialNumber =requestItem.specialNumber,
                DestAccList = new List<object>
                {
                    new {
                        DestinationAccount = requestItem.destinationIBAN,
                        DestinationAmount = requestItem.transactionAmount
                    }
                }.ToJson()
            };

            dispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, issueTransaction,TransactionKind.IssueDocument));
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            dynamic serializedResult = null;

            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<list>());

            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (IssueTransaction)transaction.TransactionObject;
            var resultMessage = string.Empty;
            switch (serializedResult)
            {
                case list result:
                    {
                        var sequenceNumber = dispatcherMessage.GetExtraValue<string>("sequenceNumber");
                        resultMessage = GenerateTypedResponse(result, cacheService, sequenceNumber);
                        var response = result.ViewDepositTransactionsInfoVOList.Last();
                        var message = await requestManager.GetThirdPartyResultMessages("Core", response.rsCode);
                        transactionObject.Message = response.errorMessage;
                        transaction.RsCode = message.RsCode;
                        transactionObject.ErrorCode = response.rsCode;
                        transactionObject.IsSuccess = message.RsCode == 1;
                        transactionObject.TransactionCode = response.transactionCode;
                        break;
                    }
                case GeneralVO gerneralvoResult:
                    {
                        resultMessage = ErrorMessage(gerneralvoResult.errorMessage);
                        var message = await requestManager.GetThirdPartyResultMessages("Core", gerneralvoResult.rsCode);
                        transactionObject.Message = gerneralvoResult.errorMessage;
                        transaction.RsCode = message.RsCode;
                        transactionObject.ErrorCode = gerneralvoResult.rsCode;
                        transactionObject.IsSuccess = message.RsCode == 1;
                        transactionObject.TransactionCode = gerneralvoResult.transactionCode;
                        break;
                    }
            }
            dispatcherMessage.EndPointResponse = resultMessage;
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        private string GenerateTypedResponse(list result, IBackendCacheService cacheService, string sequenceNumber)
        {
            if (result.ViewDepositTransactionsInfoVOList.FirstOrDefault()?.rsCode == "DE_01")
            {
                var mainItem = result.ViewDepositTransactionsInfoVOList.First();
              
                return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALfABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzABp3ZWJsb2dpYy5hcHAuR0xBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMjE4Ljg3ACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAJ3dlYmxvZ2ljLmFwcC5UcmFuc2Zlck1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwMjEwLjQ4MwAA</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:transferInternalSepahAccountsResponse xmlns:ns0=""http://ws/"">
                                 <return>
                                    <actualAmount>{mainItem.currentAmount}</actualAmount>
                                    <availableAmount>{mainItem.currentWithdrawableAmount}</availableAmount>
                                    <coreDate>{DateTime.Now.ToSepahDate()}</coreDate>
                                    <coreTime>{DateTime.Now.ToSepahTime()}</coreTime>
                                    <traceNumber>{sequenceNumber}</traceNumber>
                                 </return>
                              </ns0:transferInternalSepahAccountsResponse>
                           </S:Body>
                        </S:Envelope>";
            }
            else
            {
                var item = result.ViewDepositTransactionsInfoVOList.First();
                return ErrorMessage(item.errorMessage);
            }
        }

        protected string ErrorMessage(string errorMessage)
        {
            var datetime = DateTime.Now;
            var pc = new PersianCalendar();
            var coreDate = $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
            var coreTime = $"{pc.GetHour(datetime).ToString().PadLeft(2, '0')}{pc.GetMinute(datetime).ToString().PadLeft(2, '0')}{pc.GetSecond(datetime).ToString().PadLeft(2, '0')}";
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAI1ABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3ACd3ZWJsb2dpYy5hcHAuVHJhbnNmZXJNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC40ODMAAA==</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                 <faultcode>ns0:Server</faultcode>
                                 <faultstring>entities.GateException</faultstring>
                                 <detail>
                                    <ns0:GateException xmlns:ns0=""http://ws/"">
                                       <description>{errorMessage}</description>
                                       <errorCode>12012</errorCode>
                                       <errorMessage>{errorMessage}</errorMessage>
                                       <exceptionDate>{coreDate}</exceptionDate>
                                       <exceptionTime>{coreTime}</exceptionTime>
                                       <refId/>
                                    </ns0:GateException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";
        }

        public string DocumentItemExtraInfo(string secondaryBillSerialNumber)
        {
            if (string.IsNullOrEmpty(secondaryBillSerialNumber))
                return $"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{'gateType':'Esb'}}}}";

            var documentItemExtraInfo = new StringBuilder();

            var systemMetaData = new StringBuilder();
            systemMetaData.Append($"'secondaryBillSerialNumber':'{secondaryBillSerialNumber}',");
            systemMetaData.Append("'gateType':'Esb'");

            documentItemExtraInfo.Append($"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{{systemMetaData.ToString()}}}}}");
            return documentItemExtraInfo.ToString();
        }
    }
}
