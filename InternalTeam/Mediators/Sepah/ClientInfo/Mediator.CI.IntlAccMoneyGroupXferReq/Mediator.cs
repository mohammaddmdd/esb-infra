using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;
using System.Linq;
using Polly;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Xml.Linq;
using System.IO;

namespace Mediator.CI.IntlAccMoneyGroupXferReq
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
            var requestItem = new GroupTransferForPresentRequest(xmlElement);
            if (!requestItem.IsValid())
            {
                dispatcherMessage.EndPointResponse = ErrorMessage("مقادیر وارد شده نامعتبر است");
                dispatcherMessage.FlowState = false;
                return;
            }

            var validAccounts = dispatcherMessage.ValidAccounts?.Split(',');
            if (!string.IsNullOrWhiteSpace(dispatcherMessage.ValidAccounts) && requestItem.destinationTransferInfoList.Any(d => !validAccounts.Contains(d.destinationAccountNumber)))
            {
                logger.AccessDeniedForCurrentAccount(string.Join(",", requestItem.destinationTransferInfoList));
                dispatcherMessage.EndPointResponse = ErrorMessage("دسترسی عملیات درخواستی برای حساب مورد نظر وجود ندارد");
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

            var sourceComment = $"برداشت مبلغ {requestItem.totalAmount} ریال از شماره {requestItem.sourceAccountNumber.GetDocumentType().faName} {requestItem.sourceAccountNumber}";
            var destComment = string.Join("#", requestItem.destinationTransferInfoList.Select(d => $"واریز مبلغ {d.transactionAmount} ريال از شماره {requestItem.sourceAccountNumber.GetDocumentType().faName} {requestItem.sourceAccountNumber} به شماره {d.destinationAccountNumber.GetDocumentType().faName} {d.destinationAccountNumber}"));
            var items = string.Join("#", requestItem.destinationTransferInfoList.Select(d => $"{d.destinationAccountNumber.GetDocumentType().docType},{d.destinationAccountNumber},false,{d.transactionAmount}"));

            var transferMoneyBillNumber = await requestManager.GetBillSerialNumber("", "", long.Parse(requestItem.totalAmount));

            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

            dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                        <usecase name=""special-issue-document"" subsystem=""deposit"" pattern=""special-issue-document.txt"" transactionId=""{getTran.RequestTransactionId}"">
                            <request no=""1"">
                                <parameter key=""UID"" value=""{getTran.RequestTransactionId}"" type=""constant""/>     
                                <parameter key=""comment"" value=""سند انتقال وجه گروهی"" type=""constant""/>
                                <parameter key=""documentExtraInfo"" value="""" type=""constant""/>
                                <parameter key=""branchCode"" value=""{currentBranch}"" type=""constant""/>
                                <parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR'"" type=""query""/>
                                <parameter key=""transferMoneyBillNumber"" value=""*{requestItem.destinationTransferInfoList.FirstOrDefault()?.specialNumber}"" type=""constant""/>
                                <parameter key=""item"" value=""{requestItem.sourceAccountNumber.GetDocumentType().docType},{requestItem.sourceAccountNumber},true,{requestItem.totalAmount}#{items}"" type=""constant""/>
                                <parameter key=""itemComment"" value=""{sourceComment}#{destComment}"" type=""constant""/>
                                <parameter key=""documentItemExtraInfo"" value=""{DocumentItemExtraInfo(transferMoneyBillNumber.secondaryBillSerialNumber)}"" type=""constant""/>
                        </request>
                        </usecase>
                    </usecases>
                </list>";
            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;
            dispatcherMessage.SetExtraValue("requestItem", requestItem);

            var issueTransaction = new IssueTransaction
            {
                Amount = requestItem.totalAmount.ToSafeLong(),
                IsSuccess = false,
                SrcAccNo = requestItem.sourceAccountNumber,
                SecondaryBillSerialNumber = transferMoneyBillNumber.secondaryBillSerialNumber,
                TransactionId = getTran.TransactionId,
                ClientId = dispatcherMessage.ClientId,
                Branch = currentBranch,
                BillSerialNumber = requestItem.destinationTransferInfoList.FirstOrDefault()?.specialNumber,
                DestAccList = requestItem.destinationTransferInfoList.Select(a => new
                {
                    DestinationAccount = a.destinationAccountNumber,
                    DestinationAmount = a.transactionAmount
                }).ToJson()
            };

            dispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, issueTransaction, TransactionKind.IssueDocument));
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.GetExtraValue<GroupTransferForPresentRequest>("requestItem");
            var endPointResponse = dispatcherMessage.EndPointResponse;
            dynamic serializedResult = null;

            await Policy<dynamic>
            .Handle<InvalidOperationException>()
            .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
            .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<List>());

            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (IssueTransaction)transaction.TransactionObject;
            var resultMessage = string.Empty;
            switch (serializedResult)
            {
                case List result:
                    {
                        var sequenceNumber = dispatcherMessage.GetExtraValue<string>("sequenceNumber");
                        resultMessage = GenerateTypedResponse(result, requestItem, sequenceNumber);
                        var response = result.TransferMoneyReturnVO.Last();
                        var message = await requestManager.GetThirdPartyResultMessages("Core", response.RsCode);
                        transactionObject.Message = response.ErrorMessage;
                        transaction.RsCode = message.RsCode;
                        transactionObject.ErrorCode = response.RsCode;
                        transactionObject.IsSuccess = message.RsCode == 1;
                        transactionObject.TransactionCode = response.TransactionCode;
                        transactionObject.DocNumber = response.OtherValues?.GetValue("documentNumber") ?? string.Empty;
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

        private string GenerateTypedResponse(List result, GroupTransferForPresentRequest requestItems, string sequenceNumber)
        {
            if (result.TransferMoneyReturnVO.FirstOrDefault()?.RsCode == "DE_01")
            {
                var resultBuilder = new StringBuilder();
                var mainItem = result.TransferMoneyReturnVO.First();
                var otherItem = result.TransferMoneyReturnVO.Skip(1);

                var exceptionDate = mainItem?.ResponseDateTime?.Replace("/", "")?.Substring(0, 8);
                var exceptionTime = mainItem?.ResponseDateTime?.Substring(11)?.Replace(":", "")?.Replace(".", "");


                resultBuilder.Append($@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
<S:Header>
<WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALfABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzABp3ZWJsb2dpYy5hcHAuR0xBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMjE4Ljg3ACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAJ3dlYmxvZ2ljLmFwcC5UcmFuc2Zlck1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwMjEwLjQ4MwAA</WorkContext>
</S:Header>
<S:Body>
<ns0:groupTransferInternalSepahAccountsResponse xmlns:ns0=""http://ws/"">
<return>
<actualAmount>{requestItems.totalAmount}</actualAmount>
<availableAmount>{mainItem.CurrentWithdrawableAmount}</availableAmount>
<coreDate>{exceptionDate}</coreDate>
<coreTime>{exceptionTime}</coreTime>
<resultMap>");

                foreach (var item in otherItem)
                {
                    var requestItem = requestItems.destinationTransferInfoList.Where(r => r.destinationAccountNumber == item.DepositIBAN || r.destinationAccountNumber == item.DepositNumber).FirstOrDefault();
                    resultBuilder.Append($@"
<entry>
<key>
<destinationAccountNumber>{item.DepositIBAN}</destinationAccountNumber>
<destinationAccountType>{requestItem?.destinationAccountType}</destinationAccountType>
<gateSequence>{requestItem?.gateSequence}</gateSequence>
<optionalDescription>{requestItem?.optionalDescription}</optionalDescription>
<specialNumber>{requestItem?.specialNumber}</specialNumber>
<transactionAmount>{requestItem?.transactionAmount}</transactionAmount>
</key>
<value>{sequenceNumber}</value>
</entry>");
                }

                resultBuilder.Append($@"
</resultMap>
</return>
</ns0:groupTransferInternalSepahAccountsResponse>
</S:Body>
</S:Envelope>");

                return resultBuilder.ToString();
            }
            else
            {
                var item = result.TransferMoneyReturnVO.First();
                return ErrorMessage(item.ErrorMessage);
            }
        }

        protected string ErrorMessage(string errorMessage)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
            <S:Header>
                 <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALfABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzABp3ZWJsb2dpYy5hcHAuR0xBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMjE4Ljg3ACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAJ3dlYmxvZ2ljLmFwcC5UcmFuc2Zlck1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwMjEwLjQ4MwAA</WorkContext>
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
                        <exceptionDate>{DateTime.Now.ToSepahDate()}</exceptionDate>
                        <exceptionTime>{DateTime.Now.ToSepahTime()}</exceptionTime>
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
