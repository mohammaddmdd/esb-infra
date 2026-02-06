using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;
using System;
using System.Collections.Generic;
using System.Globalization;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.CIF.TransferSepahAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requeststr = dispatcherMessage.GetExtraValue<string>("MainRequest");
            var requestContent = string.IsNullOrWhiteSpace(requeststr) ? Encoding.UTF8.GetString(dispatcherMessage.BodyBytes) : requeststr;

            try
            {
                //var bodyBytes = dispatcherMessage.BodyBytes;
                var stream = new MemoryStream(Encoding.UTF8.GetBytes(requestContent));
                var element = XElement.Load(stream);
                //var sessionId = element.Descendants().Single(n => n.Name == "arg0").Value;
                //var cifSessionObject = await requestManager.GetCIFSession(sessionId);
                //var apiKey = cifSessionObject.ApiKey;
                //var client = await requestManager.GetClientByApiKeyAsync(apiKey);
                //var customerNumber = client.CIFNickname;
                var confirmPassword = element.GetXmlPropValue("arg1");
                var sourceAccType = element.GetXmlPropValue("arg2");
                var sourceAccNum = element.GetXmlPropValue("arg3");
                var destAccType = element.GetXmlPropValue("arg4");
                var destAccNum = element.GetXmlPropValue("arg5");
                var actDate = element.GetXmlPropValue("arg6");//?.AddSlashToDateString();
                var actTime = element.GetXmlPropValue("arg7");//?.AddSlashToDateString();
                var amount = element.GetXmlPropValue("arg8").ToSafeLong();
                var specialNumber = element.GetXmlPropValue("arg10");

                if (string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(sourceAccType) || string.IsNullOrEmpty(sourceAccNum) ||
                    string.IsNullOrEmpty(destAccType) || string.IsNullOrEmpty(destAccNum) || string.IsNullOrEmpty(actDate) ||
                    string.IsNullOrEmpty(actTime) || amount==0)
                    throw new MediatorException("Invalid Input", 1038);

                var sourceAccTypeCode = (int)(AccountTypeEnum)Enum.Parse(typeof(AccountTypeEnum), sourceAccType);
                var destAccTypeCode = (int)(AccountTypeEnum)Enum.Parse(typeof(AccountTypeEnum), destAccType);

                if (sourceAccType != "OTHER" && sourceAccTypeCode == 0)
                    throw new MediatorException("Invalid AccountType", 1038);
                if (destAccType != "OTHER" && destAccTypeCode == 0)
                    throw new MediatorException("Invalid AccountType", 1038);

                //var validAccountResult = await requestManager.IsValidAccountNumber(customerNumber, sourceAccNum);
                //if (!validAccountResult.IsSuccess)
                //    throw new MediatorException("Invalid AccountNumber", 1038);

                var validAccountResult = dispatcherMessage.GetExtraValue<string>("IsValidAccountNumber").ToSafeBool();
                if (!validAccountResult)
                    throw new MediatorException("Invalid AccountNumber", 1038);


                //var validAuthenticateResult = await requestManager.IsValidAuthenticate(sourceAccNum, confirmPassword);
                //if (!validAuthenticateResult.IsSuccess)
                //    throw new MediatorException("Invalid Authenticate", 1038);
                var validAuthenticateResult = dispatcherMessage.GetExtraValue<string>("IsValidAuthenticate").ToSafeBool();
                if (!validAuthenticateResult)
                    throw new MediatorException("Invalid Authenticate", 1038);

                var transferMoneyBillNumber = await requestManager.GetBillSerialNumber("", "", amount);
                //if (string.IsNullOrWhiteSpace(transferMoneyBillNumber.billSerialNumber))
                //    throw new MediatorException("Invalid transferMoneyBillNumber", 33);

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                var refNumber = await requestManager.GetRefNumber();
                var insertMappingResult = await requestManager.InsertTransactionMapping(getTran.TransactionId, string.Empty, dispatcherMessage.ClientId, DateTime.Now.GetShamsiDateString().Replace("/", ""), refNumber, refNumber);
                if (!insertMappingResult)
                    throw new MediatorException("Error in InsertTransactionMapping", 0);

                dispatcherMessage.SetExtraValue("refNumber", refNumber.ToString());

                var comment = $"انتقال وجه به مبلغ {amount} از {sourceAccNum.GetDocumentType().faName} {sourceAccNum} به {destAccNum.GetDocumentType().faName} {destAccNum}";

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                        <usecase name=""special-issue-document"" subsystem=""deposit"" pattern=""special-issue-document.txt"" transactionId=""{getTran.RequestTransactionId}"">
                            <request no=""1"">
                                <parameter key=""comment"" value=""{comment}"" type=""constant""/>
                                <parameter key=""documentExtraInfo"" value="""" type=""constant""/>
                                <parameter key=""branchCode"" value=""{currentBranch}"" type=""constant""/>
                                <parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode = 'IRR'"" type=""query""/>
                                <parameter key=""transferMoneyBillNumber"" value=""*{specialNumber}"" type=""constant""/>
                                <parameter key=""item"" value=""{sourceAccNum.GetDocumentType().docType},{sourceAccNum},true,{amount}#{destAccNum.GetDocumentType().docType},{destAccNum},false,{amount}"" type=""constant""/>
                                <parameter key=""itemComment"" value=""{comment}#{comment}"" type=""constant""/>
                                <parameter key=""documentItemExtraInfo"" value=""{DocumentItemExtraInfo(transferMoneyBillNumber.secondaryBillSerialNumber)}"" type=""constant""/>
                           </request>
                        </usecase>
                    </usecases>
                    </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;

                var issueTransaction = new IssueTransaction
                {
                    Amount = amount,
                    IsSuccess = false,
                    SrcAccNo = sourceAccNum,
                    SecondaryBillSerialNumber = transferMoneyBillNumber.secondaryBillSerialNumber,
                    TransactionId = getTran.TransactionId,
                    ClientId = dispatcherMessage.ClientId,
                    BillSerialNumber = specialNumber ,
                    DestAccList = new List<object>
                    {
                        new {
                            DestinationAccount = destAccNum,
                            DestinationAmount = amount
                        }
                    }.ToJson()
                };

                dispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, issueTransaction, TransactionKind.IssueDocument));
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex,ex.Message);
                var message = await requestManager.GetResultMessageByRsCode(ex.RsCode);

                var transferMoneyReturnVo = new TransferMoneyReturnVO()
                {
                    ErrorMessage = message.FaMessage,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(transferMoneyReturnVo);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var transferMoneyReturnVo = new TransferMoneyReturnVO()
                {
                    ErrorMessage = "خطای داخلی سیستم بانکی",
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(transferMoneyReturnVo);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string endPointResponse = dispatcherMessage.EndPointResponse;
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<List>());

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (IssueTransaction)transaction.TransactionObject;
                var refNumber = dispatcherMessage.GetExtraValue<string>("refNumber");

                string resultMessage = string.Empty;
                switch (serializedResult)
                {
                    case List result:
                        {
                            resultMessage = await CreateSepahResult(serializedResult, requestManager, refNumber);
                            var response = result.TransferMoneyReturnVO.Last();
                            var message = await requestManager.GetThirdPartyResultMessages("Core", response.RsCode);
                            transactionObject.Message = response.ErrorMessage;
                            transaction.RsCode = message.RsCode;
                            transactionObject.ErrorCode = response.RsCode;
                            transactionObject.IsSuccess = message.RsCode == 1;
                            transactionObject.TransactionCode = response.TransactionCode;
                            break;
                        }
                    case GeneralVO result:
                        {
                            var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                            transactionObject.Message = result.errorMessage;
                            transaction.RsCode = message.RsCode;
                            transactionObject.ErrorCode = result.rsCode;
                            transactionObject.IsSuccess = message.RsCode == 1;
                            transactionObject.TransactionCode = result.transactionCode;
                            var transferMoneyReturnVo = new TransferMoneyReturnVO()
                            {
                                ResponseDateTime = result.responseDateTime,
                                ErrorMessage = result.errorMessage,
                                RsCode = "UNSUCCESSFUL"
                            };
                            resultMessage = GetBadResponseString(transferMoneyReturnVo);
                            dispatcherMessage.FlowState = false;
                            break;
                        }
                }

                dispatcherMessage.EndPointResponse = resultMessage;
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Mediator.CIF.TransferSepahAccount failed.");
                var transferMoneyReturnVo = new TransferMoneyReturnVO
                {
                    ErrorMessage = ex.Message,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(transferMoneyReturnVo);
                dispatcherMessage.FlowState = false;
            }
        }

        private async Task<string> CreateSepahResult(List serializedResult, IRequestManager requestManager, string refNumber)
        {
            string sepahResult;

            if (serializedResult.TransferMoneyReturnVO[0].RsCode != "DE_01")
            {
                var transferMoneyReturnVo = new TransferMoneyReturnVO
                {
                    ResponseDateTime = serializedResult.TransferMoneyReturnVO[0].ResponseDateTime
                };

                transferMoneyReturnVo.RsCode = "UNSUCCESSFUL";
                transferMoneyReturnVo.ErrorMessage = serializedResult.TransferMoneyReturnVO[0].ErrorMessage;

                sepahResult = GetBadResponseString(transferMoneyReturnVo);
            }
            else
            {
                var returnList = new StringBuilder();
                var firstItem = serializedResult.TransferMoneyReturnVO?.FirstOrDefault();
                var coreDateTime = firstItem?.ResponseDateTime?.Split('-');
                var coreDate = string.Empty;
                var coreTime = string.Empty;
                if (coreDateTime?.Length >= 2)
                {
                    coreDate = coreDateTime[0].Replace("/", "").Substring(0, 8);
                    coreTime = coreDateTime[1].Replace(":", "").Replace(".", "").Substring(0, 6);
                }

                var returnItem = $@"<return>
                                        <actualAmount>{firstItem.CurrentAmount}</actualAmount>
                                        <availableAmount>{firstItem.CurrentWithdrawableAmount}</availableAmount>
                                        <coreDate>{coreDate}</coreDate>
                                        <coreTime>{coreTime}</coreTime>
                                        <traceNumber>{refNumber}</traceNumber>
                                    </return>";
                returnList.Append(returnItem);

                sepahResult = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <S:Header>
                                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAJ3ABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3ACd3ZWJsb2dpYy5hcHAuVHJhbnNmZXJNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC40ODMAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                                   </S:Header>
                                   <S:Body>
                                      <ns0:transferInternalSepahAccountsResponse xmlns:ns0=""http://ws.sepah.com/"">
                                         {returnList}
                                      </ns0:transferInternalSepahAccountsResponse>
                                   </S:Body>
                                </S:Envelope>";
            }
            return sepahResult;
        }

        private static string GetBadResponseString(TransferMoneyReturnVO item)
        {
            var datetime = DateTime.Now;
            var pc = new PersianCalendar();
            var exceptionDate = $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
            var exceptionTime = $"{pc.GetHour(datetime).ToString().PadLeft(2, '0')}{pc.GetMinute(datetime).ToString().PadLeft(2, '0')}{pc.GetSecond(datetime).ToString().PadLeft(2, '0')}";
            var res = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAImACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjUuNjIwACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzYAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                 <faultcode>ns0:Server</faultcode>
                                 <faultstring>general.exceptions.GlobalException</faultstring>
                                 <detail>
                                    <ns0:GlobalException xmlns:ns0=""http://ws.sepah.com/"">
                                       <description>{item?.ErrorMessage}</description>
                                       <errorCode>{item?.RsCode}</errorCode>
                                       <exceptionDate>{exceptionDate}</exceptionDate>
                                       <exceptionTime>{exceptionTime}</exceptionTime>
                                       <exceptionType/>
                                       <refId/>
                                    </ns0:GlobalException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";
            return res;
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
