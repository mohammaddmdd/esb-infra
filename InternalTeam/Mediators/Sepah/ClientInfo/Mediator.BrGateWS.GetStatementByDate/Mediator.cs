using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;
using System;

namespace Mediator.BrGateWS.GetStatementByDate
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                if (IsBadRequest(xmlElement))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    var viewDepositTransactionsInfoVo = new ViewDepositTransactionsInfoVO
                    {
                        ErrorMessage = message.FaMessage,
                        RsCode = "12012"
                    };
                    dispatcherMessage.EndPointResponse = GetBadResponseString(viewDepositTransactionsInfoVo);
                    dispatcherMessage.ContentType = "text/xml";
                    return;
                }
                
                var requestItem = new ViewDepositTransactionsByAccountNumberRequest()
                {
                    AccountNumber = xmlElement.GetXmlPropValue("accountNumber"),
                    FromDate = xmlElement.GetXmlPropValue("dateFrom")?.AddSlashToDateString(),
                    ToDate = xmlElement.GetXmlPropValue("dateTo")?.AddSlashToDateString(),
                };

                var validAccounts = dispatcherMessage.ValidAccounts.ToSafeString().Split(',');
                if (!string.IsNullOrWhiteSpace(dispatcherMessage.ValidAccounts) && !validAccounts.Contains(requestItem.AccountNumber))
                {
                    logger.AccessDeniedForCurrentAccount(requestItem.AccountNumber);
                    var viewDepositTransactionsInfoVo = new ViewDepositTransactionsInfoVO
                    {
                        ErrorMessage = "دسترسی عملیات درخواستی برای حساب مورد نظر وجود ندارد.",
                        RsCode = "12012"
                    };
                    dispatcherMessage.EndPointResponse = GetBadResponseString(viewDepositTransactionsInfoVo);
                    return;
                }

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""view-deposit-transactions-by-account-number"">
                                <parameter key=""UID"" value=""{requestItem.UID}"" type=""constant""/>
                                <parameter key=""accountNumber"" value=""{requestItem.AccountNumber}"" type=""constant""/>
                                <parameter key=""fromDate"" value=""{requestItem.FromDate}"" type=""constant""/>
                                <parameter key=""toDate"" value=""{requestItem.ToDate}"" type=""constant""/>
                                <parameter key=""fromTime"" value="""" type=""constant""/>
                                <parameter key=""toTime"" value="""" type=""constant""/>
                                <parameter key=""resultCount"" value="""" type=""constant""/>
                                </usecase>
                                </usecases>
                                </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Mediator.BrGateWS.GetStatementByDate failed.", ex);
                var viewDepositTransactionsInfoVo = new ViewDepositTransactionsInfoVO()
                {
                    ErrorMessage = ex.Message
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(viewDepositTransactionsInfoVo);
            }
        }
        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("dateFrom"))
                || string.IsNullOrWhiteSpace(model.GetXmlPropValue("dateTo"))
                || string.IsNullOrWhiteSpace(model.GetXmlPropValue("sequence")) 
                || model.GetXmlPropValue("sequence")?.Length > 8
                || model.GetXmlPropValue("dateFrom").Length != 8
                || model.GetXmlPropValue("dateTo").Length != 8 ;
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

                var resultMessage = string.Empty;
                switch (serializedResult)
                {
                    case List _:
                        resultMessage = await CreateSepahResult(serializedResult, requestManager);
                        break;
                    case GeneralVO result:
                        var viewDepositTransactionsInfoVo = new ViewDepositTransactionsInfoVO()
                        {
                            ResponseDateTime = result.responseDateTime,
                            ErrorMessage = result.errorMessage,
                            RsCode = "12012"
                        };
                        resultMessage = GetBadResponseString(viewDepositTransactionsInfoVo);
                        break;
                }

                dispatcherMessage.EndPointResponse = resultMessage;// + $@"<serializedResult>  + {dispatcherMessage.EndPointResponse} </serializedResult>";
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Mediator.BrGateWS.GetStatementByDate failed.", ex);
                var viewDepositTransactionsInfoVo = new ViewDepositTransactionsInfoVO
                {
                    ErrorMessage = ex.Message,
                    RsCode = "12012"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(viewDepositTransactionsInfoVo);
            }
        }

        private async Task<string> CreateSepahResult(List serializedResult, IRequestManager requestManager)
        {
            string sepahResult;
            if (serializedResult.ViewDepositTransactionsInfoVOList.Count == 1 &&
                string.IsNullOrWhiteSpace(serializedResult?.ViewDepositTransactionsInfoVOList[0]?.Bed) &&
                string.IsNullOrWhiteSpace(serializedResult?.ViewDepositTransactionsInfoVOList[0]?.Bes))
            {
                var viewDepositTransactionsInfoVo = new ViewDepositTransactionsInfoVO
                {
                    ResponseDateTime = serializedResult?.ViewDepositTransactionsInfoVOList[0]?.ResponseDateTime
                };

                if (serializedResult?.ViewDepositTransactionsInfoVOList[0]?.RsCode == "DE_01")
                {
                    viewDepositTransactionsInfoVo.RsCode = "1039";// "NOT_EXIST_RECORD";
                    viewDepositTransactionsInfoVo.ErrorMessage = "موردی یافت نشد";
                }
                else
                {
                    viewDepositTransactionsInfoVo.RsCode = "12012";
                    viewDepositTransactionsInfoVo.ErrorMessage = serializedResult?.ViewDepositTransactionsInfoVOList[0]?.ErrorMessage;
                }

                sepahResult = GetBadResponseString(viewDepositTransactionsInfoVo);
            }
            else
            {
                var returnList = new StringBuilder();
                foreach (var item in serializedResult.ViewDepositTransactionsInfoVOList)
                {
                    var accountNumber = (!string.IsNullOrEmpty(item.AccountNumber)) ? item.AccountNumber.Replace(".", "") : "0";
                    var acquireCode = (!string.IsNullOrEmpty(item?.OtherValues?.GetValue("acquireCode"))) ? item?.OtherValues?.GetValue("acquireCode") : "";
                    var acquirerImd = (!string.IsNullOrEmpty(item?.OtherValues?.GetValue("acquirerImd"))) ? item?.OtherValues?.GetValue("acquirerImd") : "0";
                    var balanceAmount = (!string.IsNullOrEmpty(item.BalanceAmount)) ? item.BalanceAmount : "0";
                    var bed = !string.IsNullOrEmpty(item.Bed) ? item.Bed : "0";
                    var bes = !string.IsNullOrEmpty(item.Bes) ? item.Bes : "0";
                    var cardNumber = !string.IsNullOrEmpty(item?.OtherValues?.GetValue("cardNumber")) ? item?.OtherValues?.GetValue("cardNumber") : "0";
                    var gateSequence = !string.IsNullOrEmpty(item?.OtherValues?.GetValue("gateSequence")) ? item?.OtherValues?.GetValue("gateSequence") : "0";
                    var operatorCode = long.Parse(!string.IsNullOrEmpty(item.OperatorCode) ? item.OperatorCode : "0") > 2147483646 ? 2147483646 : long.Parse(!string.IsNullOrEmpty(item.OperatorCode) ? item.OperatorCode : "0");
                    var rrn = (!string.IsNullOrEmpty(item?.OtherValues?.GetValue("rrn"))) ? item?.OtherValues?.GetValue("rrn") : "";
                    var sideAccountNumber = (!string.IsNullOrEmpty(item?.OtherValues?.GetValue("sideAccountNumber"))) ? item?.OtherValues?.GetValue("sideAccountNumber") : "";
                    var sideCardNumber = (!string.IsNullOrEmpty(item?.OtherValues?.GetValue("sideCardNumber"))) ? item?.OtherValues?.GetValue("sideCardNumber") : "0";
                    var sideImd = (!string.IsNullOrEmpty(item?.OtherValues?.GetValue("sideImd"))) ? item?.OtherValues?.GetValue("sideImd") : "0";
                    var sideNationalCode = (!string.IsNullOrEmpty(item.SideNationalCode)) ? item.SideNationalCode : "0";
                    var terminalNumber = (!string.IsNullOrEmpty(item?.OtherValues?.GetValue("terminalNumber"))) ? item?.OtherValues?.GetValue("terminalNumber") : "";
                    var specialNumber = (!string.IsNullOrEmpty(item.SpecialNumber)) ? item.SpecialNumber : "";
                    var tranDesc = !string.IsNullOrEmpty(item.Bed) ? "ENTEGHAL" : !string.IsNullOrEmpty(item.Bes) ? "VARIZ" : await requestManager.CoreStatementMappings(item.TransactionDescriptionCode);

                    var returnItem = $@"<return>
                                    <accountNumber>{accountNumber}</accountNumber>
                                    <acquireCode>{acquireCode}</acquireCode>
                                    <acquireName>{item?.OtherValues?.GetValue("acquireName") ?? ""}</acquireName>
                                    <acquirerImd>{acquirerImd}</acquirerImd>
                                    <balanceAmount>{balanceAmount}</balanceAmount>
                                    <bed>{bed}</bed>
                                    <bes>{bes}</bes>
                                    <cardNumber>{cardNumber}</cardNumber>
                                    <coreDate>{item?.OtherValues?.GetValue("coreDate")?.Replace("/", "").Substring(0, 8) ?? "0"}</coreDate>
                                    <coreTime>{item?.OtherValues?.GetValue("coreTime")?.Replace(":", "").Replace(".", "").Substring(0, 6) ?? "0"}</coreTime>
                                    <docNumber>{item.DocNumber.Split('_').Last()}</docNumber>
                                    <gateSequence>{gateSequence}</gateSequence>
                                    <gateType>INTRANET</gateType>
                                    <id>0</id>
                                    <operatorCode>{operatorCode}</operatorCode>
                                    <optionalDescription>{item?.OtherValues?.GetValue("optionalDescription") ?? ""}</optionalDescription>
                                    <pursuitNumber>{item.DocNumber.Split('_').Last()}</pursuitNumber>
                                    <rrn>{rrn}</rrn>
                                    <sideAccountNumber>{sideAccountNumber}</sideAccountNumber>
                                    <sideCardNumber>{sideCardNumber}</sideCardNumber>
                                    <sideImd>{sideImd}</sideImd>
                                    <sideName>{item?.OtherValues?.GetValue("sideName") ?? ""}</sideName>
                                    <sideNationalCode>{sideNationalCode}</sideNationalCode>
                                    <specialNumber>{specialNumber}</specialNumber>
                                    <terminalNumber>{terminalNumber}</terminalNumber>
                                    <transactionDate>{item?.TransactionDate?.Replace("/", "").Substring(0, 8) ?? "0"}</transactionDate>
                                    <transactionDescriptionCode>{tranDesc}</transactionDescriptionCode>
                                    <transactionTime>{item?.TransactionTime?.Replace(":", "").Replace(".", "").Substring(0, 6) ?? "0"}</transactionTime>
                                 </return>";

                    returnList.Append(returnItem);

                }

                sepahResult =
                    $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                     <S:Header>
                        <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHXABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMgAhd2VibG9naWMuYXBwLlN0YXRlbWVudEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzA0MjcuMTU3ACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDkyMC4zMjYAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAA</WorkContext>
                     </S:Header>
                     <S:Body>
                        <ns0:getStatementByDateResponse xmlns:ns0=""http://ws/"">
                        {returnList.ToString()} 
                        </ns0:getStatementByDateResponse>
                     </S:Body>
                    </S:Envelope>";
            }
            return sepahResult;
        }

        private static string GetBadResponseString(ViewDepositTransactionsInfoVO item)
        {
            var res = $@"
                        <S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTExLjMyNAAA</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                 <faultcode>ns0:Server</faultcode>
                                 <faultstring>entities.GateException</faultstring>
                                 <detail>
                                    <ns0:GateException xmlns:ns0=""http://ws/"">
                                       <description>{(string.IsNullOrWhiteSpace(item?.ErrorMessage) ? "خطای داخلی سیستم بانکی" : item.ErrorMessage)}</description>
                                       <errorCode>{item?.RsCode}</errorCode>
                                       <errorMessage>{(string.IsNullOrWhiteSpace(item?.ErrorMessage) ? "خطای داخلی سیستم بانکی" : item.ErrorMessage)}</errorMessage>
                                       <exceptionDate>{DateTime.Now.ToSepahDate()}</exceptionDate>
                                       <exceptionTime>{DateTime.Now.ToSepahTime()}</exceptionTime>
                                       <refId/>
                                    </ns0:GateException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";
            return res;
        }
    }

}
