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
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.CIF.TransferInternalSepahAccountsWithDubbing
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestStr = dispatcherMessage.GetExtraValue<string>("MainRequest");
                var requestContent = string.IsNullOrWhiteSpace(requestStr) ? Encoding.UTF8.GetString(dispatcherMessage.BodyBytes) : requestStr;

                var stream = new MemoryStream(Encoding.UTF8.GetBytes(requestContent));
                var element = XElement.Load(stream);
                var orderId = element.GetXmlPropValue("arg1");
                var confirmPassword = element.GetXmlPropValue("arg2");
                var sourceAccType = element.GetXmlPropValue("arg3");
                var sourceAccNum = element.GetXmlPropValue("arg4");
                var destAccType = element.GetXmlPropValue("arg5");
                var destAccNum = element.GetXmlPropValue("arg6");
                var actDate = element.GetXmlPropValue("arg7");
                var actTime = element.GetXmlPropValue("arg8");
                var optionalDescription = element.GetXmlPropValue("arg10");
                var specialNumber = element.GetXmlPropValue("arg11");
                var amount = element.GetXmlPropValue("arg9").ToSafeLong();

                if (string.IsNullOrEmpty(orderId) || string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(sourceAccType) ||
                    string.IsNullOrEmpty(sourceAccNum) || string.IsNullOrEmpty(destAccType) || string.IsNullOrEmpty(destAccNum) ||
                    string.IsNullOrEmpty(actDate) || string.IsNullOrEmpty(actTime) || amount == 0)
                    throw new MediatorException("Invalid Input", 1038);

                var sourceAccTypeCode = await requestManager.SepahAccountTypeMappings(sourceAccType);
                if (sourceAccType != "OTHER" && sourceAccTypeCode == "0")
                    throw new MediatorException("Invalid AccountType", 1038);

                var destAccTypeCode = await requestManager.SepahAccountTypeMappings(destAccType);
                if (destAccType != "OTHER" && destAccTypeCode == "0")
                    throw new MediatorException("Invalid AccountType", 1038);

                var transferMoneyBillNumber = await requestManager.GetBillSerialNumber("", "", amount);
                //if (string.IsNullOrWhiteSpace(specialNumber))
                //    throw new MediatorException("Invalid transferMoneyBillNumber", 33);

                //var getTran = await dispatcherMessage.GetTransactionId();
                //if (!getTran.IsSuccess)
                //    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                var tidResponse = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, orderId);
                if (!tidResponse.IsSuccess)
                    throw new MediatorException("Error in GenerateTidByOrderid", 0);

                var getTran = await dispatcherMessage.GetTransactionIdVer02(tidResponse.TrxId);
                if (!getTran.IsSuccess)
                    throw new MediatorException("Error in GetTid", getTran.RsCode);

                var refNumber = await requestManager.GetRefNumber();
                var inserMapping = await requestManager.InsertTransactionMapping(getTran.TransactionId, string.Empty, dispatcherMessage.ClientId, DateTime.Now.GetShamsiDateString().Replace("/", ""), refNumber, refNumber);
                if (!inserMapping)
                    throw new MediatorException("Error in InsertTransactionMapping", 0);

                dispatcherMessage.SetExtraValue("refNumber", refNumber.ToString());

                //var (isSuccess, rsCode) = await requestManager.InsertNonEsbTransactionId(dispatcherMessage.ClientId + "-" + orderId);
                //if (!isSuccess)
                //    throw new MediatorException("کد مرجع تراکنش تکراری می باشد", rsCode);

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
                    BillSerialNumber = specialNumber,
                    DestAccList = new List<object>
                    {
                        new {
                            DestinationAccount = destAccNum,
                            DestinationAmount = amount
                        }
                    }.ToJson(),
                    DataKind = (int)TransactionKind.IssueDocument
                };

                dispatcherMessage.Transactions.Add(new Transaction<IssueTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, issueTransaction, TransactionKind.IssueDocument));

            }
            catch (MediatorException mex)
            {
                logger.LogWarning(mex, "Mediator.CIF.TransferInternalSepahAccountsWithDubbing failed.", mex);
                var message = await requestManager.GetResultMessageByRsCode(mex.RsCode);
                var transferMoneyReturnVo = new TransferMoneyReturnVO
                {
                    ErrorMessage = message.FaMessage,
                    RsCode = mex.RsCode == 1056 || mex.RsCode == 1735 ? "DUPLICATE_ORDER_ID_ERROR" : "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(transferMoneyReturnVo);
                dispatcherMessage.FlowState = false;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Mediator.CIF.TransferInternalSepahAccountsWithDubbing failed.", ex);
                var transferMoneyReturnVo = new TransferMoneyReturnVO()
                {
                    ErrorMessage = (ex is MediatorException) ? ((MediatorException)ex).Message : ex.Message,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(transferMoneyReturnVo);
                dispatcherMessage.FlowState = false;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;
                dynamic serializedResult = null;

                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<List>());

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (IssueTransaction)transaction.TransactionObject;
                var refNumber = dispatcherMessage.GetExtraValue<string>("refNumber");

                var resultMessage = string.Empty;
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
                logger.MediatorOutFlowCatch("Mediator.CIF.TransferInternalSepahAccountsWithDubbing failed.", ex);
                var transferMoneyReturnVo = new TransferMoneyReturnVO()
                {
                    ErrorMessage = ex.Message,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(transferMoneyReturnVo);
                dispatcherMessage.FlowState = false;
            }
        }

        private static async Task<string> CreateSepahResult(List serializedResult, IRequestManager requestManager, string refNumber)
        {
            string sepahResult;

            if (serializedResult.TransferMoneyReturnVO[0].RsCode != "DE_01")
            {
                var transferMoneyReturnVo = new TransferMoneyReturnVO()
                {
                    ResponseDateTime = serializedResult.TransferMoneyReturnVO[0].ResponseDateTime
                };

                transferMoneyReturnVo.RsCode = "UNSUCCESSFUL";
                transferMoneyReturnVo.ErrorMessage = serializedResult.TransferMoneyReturnVO[0].ErrorMessage;

                sepahResult = GetBadResponseString(transferMoneyReturnVo);
            }
            else
            {
                var firstItem = serializedResult.TransferMoneyReturnVO?.FirstOrDefault();
                var coreDateTime = firstItem?.ResponseDateTime?.Split('-');
                var coreDate = string.Empty;
                var coreTime = string.Empty;
                if (coreDateTime?.Length >= 2)
                {
                    coreDate = coreDateTime[0].Replace("/", "").Substring(0, 8);
                    coreTime = coreDateTime[1].Replace(":", "").Replace(".", "").Substring(0, 8);
                }

                sepahResult = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <S:Header>
                                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAJ3ABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3ACd3ZWJsb2dpYy5hcHAuVHJhbnNmZXJNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC40ODMAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTgxMDE4LjMwMDAAAA==</WorkContext>
                                   </S:Header>
                                   <S:Body>
                                      <ns0:transferInternalSepahAccountsWithDubbingResponse xmlns:ns0=""http://ws.sepah.com/"">
                                          <return>
                                            <actualAmount>{firstItem?.CurrentAmount}</actualAmount>
                                            <availableAmount>{firstItem?.CurrentWithdrawableAmount}</availableAmount>
                                            <coreDate>{coreDate}</coreDate>
                                            <coreTime>{coreTime}</coreTime>
                                            <traceNumber>{refNumber}</traceNumber>
                                          </return> 
                                      </ns0:transferInternalSepahAccountsWithDubbingResponse>
                                   </S:Body>
                                </S:Envelope>";
            }
            return sepahResult;
        }

        private static string GetBadResponseString(TransferMoneyReturnVO item)
        {
            var exceptionDate = item?.ResponseDateTime?.Replace("/", "")?.Substring(0, 8);
            var exceptionTime = item?.ResponseDateTime?.Substring(11)?.Replace(":", "")?.Replace(".", "");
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
                           <description>{item.ErrorMessage}</description>
                           <errorCode>{item.RsCode}</errorCode>
                           <exceptionDate>{exceptionDate}</exceptionDate>
                           <exceptionTime>{exceptionTime}</exceptionTime>
                           <exceptionType/>
                           <refId/>
                        </ns0:GlobalException>
                     </detail>
                  </ns0:Fault>
               </S:Body>
            </S:Envelope>";
            if (item.RsCode == "DUPLICATE_ORDER_ID_ERROR")
            {
                res = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                             <faultcode>ns0:Server</faultcode>
                             <faultstring>com.sepah.entities.model.GateException</faultstring>
                             <detail>
                                <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                   <description>{item.ErrorMessage}</description>
                                   <errorCode>{item.RsCode}</errorCode>
                                </ns0:GateException>
                             </detail>
                          </ns0:Fault>
                       </S:Body>
                    </S:Envelope>";
            }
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
