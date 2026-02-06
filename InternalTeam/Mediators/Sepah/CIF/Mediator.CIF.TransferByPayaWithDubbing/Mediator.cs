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
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Globalization;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.CIF.TransferByPayaWithDubbing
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

                var customerNumber = dispatcherMessage.Client.CIFNickname;
                var orderId = element.GetXmlPropValue("arg1");
                var confirmPassword = element.GetXmlPropValue("arg2");
                var sourceAccType = element.GetXmlPropValue("arg3");
                var sourceAccNum = element.GetXmlPropValue("arg4");
                var destAccNum = element.GetXmlPropValue("arg5");
                var fName = element.GetXmlPropValue("arg6");
                var lName = element.GetXmlPropValue("arg7");
                var address = element.GetXmlPropValue("arg8");
                var tel = element.GetXmlPropValue("arg9"); //long
                var postalCode = element.GetXmlPropValue("arg10");
                var nationalCode = element.GetXmlPropValue("arg11"); //long
                var branchCode = element.GetXmlPropValue("arg12"); //integer
                var actDate = element.GetXmlPropValue("arg13"); //integer
                //var actTime = element.GetXmlPropValue("arg14"); //integer
                var amount = element.GetXmlPropValue("arg15").ToSafeLong(); //integer
                var optionalDescription = element.GetXmlPropValue("arg16");
                var specialNumber = element.GetXmlPropValue("arg17");

                if (string.IsNullOrEmpty(orderId) || string.IsNullOrEmpty(confirmPassword) ||
                    string.IsNullOrEmpty(sourceAccType) ||
                    !Enum.IsDefined(typeof(AccountTypeEnum), sourceAccType) ||
                    string.IsNullOrEmpty(sourceAccNum) || string.IsNullOrEmpty(destAccNum) ||
                    string.IsNullOrEmpty(fName) || string.IsNullOrEmpty(lName) ||
                    string.IsNullOrEmpty(actDate) ||
                     amount == 0 ||
                    string.IsNullOrWhiteSpace(optionalDescription) ||
                    !actDate.IsPersianDateValid())
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var sourceAccTypeCode = await requestManager.SepahAccountTypeMappings(sourceAccType);

                if (sourceAccType != "OTHER" && sourceAccTypeCode == "0")
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    return;
                }

                //var getTran = await dispatcherMessage.GetTransactionId();
                //if (!getTran.IsSuccess)
                //{
                //    var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                //    dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage);
                //    dispatcherMessage.FlowState = false;
                //    return;
                //}
                var tidResponse = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, orderId);
                if (!tidResponse.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage);
                    dispatcherMessage.ContentType = "text/xml";
                    return;
                }

                var getTran = await dispatcherMessage.GetTransactionIdVer02(tidResponse.TrxId);
                if (!getTran.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                    dispatcherMessage.ContentType = "text/xml";
                    return;
                }
                var refNumber = await requestManager.GetRefNumber();
                var insertMappingResult = await requestManager.InsertTransactionMapping(getTran.TransactionId, string.Empty, dispatcherMessage.ClientId, DateTime.Now.GetShamsiDateString().Replace("/", ""), refNumber, refNumber);
                if (!insertMappingResult)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    return;
                }
                dispatcherMessage.SetExtraValue("refNumber", refNumber.ToString());

                //var insertTransResult = await requestManager.InsertNonEsbTransactionId(dispatcherMessage.ClientId + "-" + orderId);
                //if (!insertTransResult.IsSuccess)
                //{
                //    var message = await requestManager.GetResultMessageByRsCode(insertTransResult.rsCode);
                //    dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage);
                //    dispatcherMessage.FlowState = false;
                //    return;
                //}
                var comment = $"انتقال وجه پایا از {sourceAccNum} به {destAccNum} به مبلغ {amount}";

                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                string coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""register-ct-request"" transactionId=""{getTran.RequestTransactionId}"">
                                    <parameter key=""senderReturnDepositNumber"" value="""" type=""constant""/>
                                    <parameter key=""sourceDepositNumber"" value=""{sourceAccNum}"" type=""constant""/>
                                    <parameter key=""customerNumber"" value=""{customerNumber}"" type=""constant""/>
                                    <parameter key=""melliCode"" value=""{nationalCode.PadLeft(10, '0')}"" type=""constant""/>
                                    <parameter key=""receiverName"" value=""{fName}"" type=""constant""/>
                                    <parameter key=""destBankCode"" value="""" type=""constant""/>
                                    <parameter key=""destIBAN"" value=""{destAccNum}"" type=""constant""/>
                                    <parameter key=""dueDate"" value=""{actDate.AddSlashToDateString()}"" type=""constant""/>
                                    <parameter key=""sourceTMBillNumber"" value="""" type=""constant""/>
                                    <parameter key=""amount"" value=""{amount}"" type=""constant""/>
                                    <parameter key=""transactionChannelType"" value=""INTERNET"" type=""constant""/>
                                    <parameter key=""autoConfirmRequest"" value=""false""  type=""constant""/>
                                    <parameter key=""comment"" value=""انتقال وجه پایا"" type=""constant""/>
                                    <parameter key=""srcComment"" value=""{comment}"" type=""constant""/>
                                    <parameter key=""destComment"" value=""{comment}"" type=""constant""/>
                                    <parameter key=""address"" value=""{address}"" type=""constant""/>
                                    <parameter key=""phoneNumber"" value=""{tel}"" type=""constant""/>
                                    <parameter key=""mobileNumber"" value="""" type=""constant""/>
                                    <parameter key=""transactionBillNumber"" value=""{specialNumber}"" type=""constant""/>
                                    <parameter key=""detailType""  value=""19"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;

                var payaDetail = new PayaTransaction
                {
                    TransactionId = getTran.TransactionId,
                    CustomerNumber = customerNumber,
                    DestinationIBAN = destAccNum,
                    NationalCode = nationalCode.PadLeft(10, '0'),
                    Amount = amount.ToString(),
                    SourceDepositNumber = sourceAccNum,
                    DepositIBAN = destAccNum,
                    SpecialNumber = specialNumber,
                    FullName = fName + "," + lName,
                    DestAccount = destAccNum,
                    IsAutoVerify = true,
                    AccountType = sourceAccType,
                    IsDirectVerify = false,
                    DataKind = (int)TransactionKind.Paya
                };

                dispatcherMessage.Transactions.Add(new Transaction<PayaTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, payaDetail, TransactionKind.Paya));

            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Mediator.CIF.TransferByPayaWithDubbing Failed", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage);
                dispatcherMessage.FlowState = false;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic serializedResult = null;

                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ACHCreditTransferRegistrationVO>());


                var transaction = dispatcherMessage?.Transactions?.Last();
                var transactionDetail = (PayaTransaction)transaction?.TransactionObject;

                string resultMessage = string.Empty;
                switch (serializedResult)
                {
                    case ACHCreditTransferRegistrationVO result:
                        {
                            var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                            if (message.RsCode == 1)
                            {
                                var refNumber = dispatcherMessage.GetExtraValue<string>("refNumber");
                                resultMessage = CreateSepahResult(serializedResult, refNumber);
                                transactionDetail.Id = result.Cts?.CTRequestReturnResult?.Id;
                                transactionDetail.TransferMoneyBillNumber = result.Cts?.CTRequestReturnResult?.TransferMoneyBillNumber;
                                transactionDetail.EndToEndId = result.Cts?.CTRequestReturnResult?.EndToEndId;
                                transactionDetail.CustomerNumber = result.Cts?.CTRequestReturnResult?.CustomerNumber;
                                transactionDetail.DestinationIBAN = result.Cts?.CTRequestReturnResult?.DestinationIBAN;
                                transactionDetail.NationalCode = result.Cts?.CTRequestReturnResult?.NationalCode;
                                transactionDetail.Amount = result.Cts?.CTRequestReturnResult?.Amount;
                                transactionDetail.SourceDepositNumber = result.Cts?.CTRequestReturnResult?.SourceDepositNumber;
                                transactionDetail.DepositIBAN = result.Cts?.CTRequestReturnResult?.DepositIBAN;
                                transactionDetail.TransactionCode = result.Cts?.CTRequestReturnResult?.TransactionCode;
                            }
                            else
                            {
                                resultMessage = GetBadResponseString(result.errorMessage);
                                dispatcherMessage.FlowState = false;
                            }
                            transactionDetail.IsSuccess = message.RsCode == 1;
                            transaction.RsCode = message.RsCode;
                            transactionDetail.ErrorCode = result.rsCode;
                            transactionDetail.Message = result.errorMessage;
                        }
                        break;
                    case GeneralVO result:
                        {
                            var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                            transactionDetail.IsSuccess = message.RsCode == 1;
                            transaction.RsCode = message.RsCode;
                            transactionDetail.ErrorCode = result.rsCode;
                            transactionDetail.Message = result.errorMessage;
                            transactionDetail.TransactionCode = result.transactionCode;

                            resultMessage = GetBadResponseString(result.errorMessage);
                            dispatcherMessage.FlowState = false;
                            break;
                        }
                }

                dispatcherMessage.EndPointResponse = resultMessage;
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Mediator.CIF.TransferByPayaWithDubbing Failed", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = GetBadResponseString(message.FaMessage);
                dispatcherMessage.FlowState = false;
            }
        }

        private string CreateSepahResult(ACHCreditTransferRegistrationVO serializedResult, string refNumber)
        {
            var item = serializedResult.Cts.CTRequestReturnResult;
            var coreDateTime = serializedResult?.responseDateTime?.Split('-');
            var coreDate = string.Empty;
            var coreTime = string.Empty;
            if (coreDateTime?.Length >= 2)
            {
                coreDate = coreDateTime[0].Replace("/", "").Substring(0, 8);
                coreTime = coreDateTime[1].Replace(":", "").Replace(".", "").Substring(0, 8);
            }

            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                               <S:Header>
                                  <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALWABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJXdlYmxvZ2ljLmFwcC5QYXlhU2F0bmFIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MDcyMS42OAAad2VibG9naWMuYXBwLkdMQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTIxOC44NwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAJ3dlYmxvZ2ljLmFwcC5UcmFuc2Zlck1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwMjEwLjQ4MwAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5ODEwMTguMzAwMAAA</WorkContext>
                               </S:Header>
                               <S:Body>
                                  <ns0:transferByPayaWithDubbingResponse xmlns:ns0=""http://ws.sepah.com/"">
                                     <return>
                                        <actualAmount>0</actualAmount>
                                        <availableAmount>0</availableAmount>
                                        <coreDate>{coreDate}</coreDate>
                                        <coreTime>{coreTime}</coreTime>
                                        <payaSatnaTraceNumber>{item?.EndToEndId}</payaSatnaTraceNumber>
                                        <traceNumber>{refNumber}</traceNumber>
                                     </return>   
                                  </ns0:transferByPayaWithDubbingResponse>
                               </S:Body>
                            </S:Envelope>";
        }

        private static string GetBadResponseString(string message)
        {
            var res = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALWABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMTEyLjYyNgAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJXdlYmxvZ2ljLmFwcC5QYXlhU2F0bmFIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MDcyMS42OAAad2VibG9naWMuYXBwLkdMQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTIxOC44NwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzkAJ3dlYmxvZ2ljLmFwcC5UcmFuc2Zlck1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwMjEwLjQ4MwAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5ODEwMTguMzAwMAAA</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:transferByPayaWithDubbingResponse xmlns:ns0=""http://ws.sepah.com/"">
                             <return>
                                <errorMessageList>
                                   <description>{message}</description>
                                   <errorCode>UNSUCCESSFUL</errorCode>
                                </errorMessageList>
                             </return>
                          </ns0:transferByPayaWithDubbingResponse>
                       </S:Body>
                    </S:Envelope>";
            return res;
        }

        private static string FillFailedTemplateResult(Message message)
        {
            var errorCode = message.RsCode == 1735 ?
                "DUPLICATE_ORDER_ID_ERROR" :
                "UNKNOWN_ERROR";

            var res = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALWABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMTEyLjYyNgAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJXdlYmxvZ2ljLmFwcC5QYXlhU2F0bmFIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MDcyMS42OAAad2VibG9naWMuYXBwLkdMQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTIxOC44NwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzkAJ3dlYmxvZ2ljLmFwcC5UcmFuc2Zlck1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwMjEwLjQ4MwAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5ODEwMTguMzAwMAAA</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:transferByPayaWithDubbingResponse xmlns:ns0=""http://ws.sepah.com/"">
                             <return>
                                <errorMessageList>
                                   <description>{message.FaMessage}</description>
                                   <errorCode>{errorCode}</errorCode>
                                </errorMessageList>
                             </return>
                          </ns0:transferByPayaWithDubbingResponse>
                       </S:Body>
                    </S:Envelope>";
            return res;
        }
    }
}
