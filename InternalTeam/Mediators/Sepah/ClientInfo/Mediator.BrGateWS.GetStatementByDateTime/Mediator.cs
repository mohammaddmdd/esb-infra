using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;

namespace Mediator.BrGateWS.GetStatementByDateTime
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

                var requestItem = new ViewDepositTransactionsByAccountNumberRequest
                {
                    AccountNumber = xmlElement.GetXmlPropValue("accountNumber"),
                    FromDate = xmlElement.GetXmlPropValue("dateState")?.AddSlashToDateString(),
                    ToDate = xmlElement.GetXmlPropValue("dateState")?.AddSlashToDateString(),
                    FromTime = xmlElement.GetXmlPropValue("timeFrom").ToSafeString().PadLeft(6, '0')?.AddColonToTimeString(),
                    ToTime = xmlElement.GetXmlPropValue("timeTo")?.AddColonToTimeString()
                };


                var validAccounts = dispatcherMessage.ValidAccounts?.Split(',');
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
                                <parameter key=""fromTime"" value=""{requestItem.FromTime}"" type=""constant""/>
                                <parameter key=""toTime"" value=""{requestItem.ToTime}"" type=""constant""/>
                                <parameter key=""resultCount"" value="""" type=""constant""/>
                                </usecase>
                                </usecases>
                                </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Mediator.BrGateWS.GetStatementByDateTime failed.", ex);
                var viewDepositTransactionsInfoVo = new ViewDepositTransactionsInfoVO
                {
                    ErrorMessage = ex.Message,
                    RsCode = "12012"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(viewDepositTransactionsInfoVo);
            }
        }
        private bool IsBadRequest(XElement model)
        {
            return
                    string.IsNullOrWhiteSpace(model.GetXmlPropValue("timeTo"))
                   || string.IsNullOrWhiteSpace(model.GetXmlPropValue("dateState"))
                   || model.GetXmlPropValue("timeTo").Length != 6
                   || model.GetXmlPropValue("dateState").Length != 8;
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;
                dynamic serializedResult = null;

                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<List>());

                var resultMessage = string.Empty;
                switch (serializedResult)
                {
                    case List _:
                        resultMessage = await CreateSepahResult(serializedResult, requestManager, dispatcherMessage);
                        break;
                    case GeneralVO result:
                        var viewDepositTransactionsInfoVo = new ViewDepositTransactionsInfoVO
                        {
                            ResponseDateTime = result.responseDateTime,
                            ErrorMessage = result.errorMessage
                        };
                        resultMessage = GetBadResponseString(viewDepositTransactionsInfoVo);
                        break;
                }

                dispatcherMessage.EndPointResponse = resultMessage;// + $@"<serializedResult>  + {dispatcherMessage.EndPointResponse} </serializedResult>";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Mediator.BrGateWS.GetStatementByDateTime failed.", ex);
                var viewDepositTransactionsInfoVo = new ViewDepositTransactionsInfoVO
                {
                    ErrorMessage = ex.Message,
                    RsCode = "12012"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(viewDepositTransactionsInfoVo);
            }
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        private static async Task<string> CreateSepahResult(List serializedResult, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            var mediatorOptions = dispatcherMessage.ApiOptions;
            string gateType = mediatorOptions["SepahGateType"];

            string sepahResult;
            if (serializedResult.ViewDepositTransactionsInfoVOList.Count == 1 &&
                string.IsNullOrWhiteSpace(serializedResult.ViewDepositTransactionsInfoVOList[0].Bed) &&
                string.IsNullOrWhiteSpace(serializedResult.ViewDepositTransactionsInfoVOList[0].Bes))
            {
                var viewDepositTransactionsInfoVo = new ViewDepositTransactionsInfoVO
                {
                    ResponseDateTime = serializedResult.ViewDepositTransactionsInfoVOList[0].ResponseDateTime
                };

                if (serializedResult.ViewDepositTransactionsInfoVOList[0].RsCode == "DE_01")
                {
                    viewDepositTransactionsInfoVo.RsCode = "1039";// "NOT_EXIST_RECORD";
                    viewDepositTransactionsInfoVo.ErrorMessage = "موردی یافت نشد";
                }
                else
                {
                    viewDepositTransactionsInfoVo.RsCode = "12012";
                    viewDepositTransactionsInfoVo.ErrorMessage = serializedResult.ViewDepositTransactionsInfoVOList[0].ErrorMessage;
                }

                sepahResult = GetBadResponseString(viewDepositTransactionsInfoVo);
            }
            else
            {
                var returnList = new StringBuilder();
                foreach (var item in serializedResult.ViewDepositTransactionsInfoVOList)
                {
                    var gatetype = item?.OtherValues?.GetValue("gateType").ToSafeNullEmpty("INTRANET");
                    if (!Enum.IsDefined(typeof(GateType), gatetype))
                        gatetype = "INTRANET";

                    var tranDesc = !string.IsNullOrEmpty(item.Bed) ? "ENTEGHAL" : !string.IsNullOrEmpty(item.Bes) ? "VARIZ" : await requestManager.CoreStatementMappings(item.TransactionDescriptionCode);
                    var returnItem = $@"<return>
                                    <accountNumber>{item.AccountNumber.Replace(".", "").ToSafeLong()}</accountNumber>
                                    <acquireCode>{item.OtherValues?.GetValue("acquireCode") ?? ""}</acquireCode>
                                    <acquireName>{item.OtherValues?.GetValue("acquireName") ?? ""}</acquireName>
                                    <acquirerImd>{item.OtherValues?.GetValue("acquirerImd").ToZeroDefault()}</acquirerImd>
                                    <balanceAmount>{item.BalanceAmount.ToZeroDefault()}</balanceAmount>
                                    <bed>{item.Bed.ToZeroDefault()}</bed>
                                    <bes>{item.Bes.ToZeroDefault()}</bes>
                                    <cardNumber>{item.OtherValues?.GetValue("cardNumber").ToZeroDefault()}</cardNumber>
                                    <coreDate>{item.OtherValues?.GetValue("coreDate").ToSafeSepahDate().ToZeroDefault()}</coreDate>
                                    <coreTime>{item.OtherValues?.GetValue("coreTime")?.Replace(":", "").Replace(".", "").Substring(0, 6).ToZeroDefault()}</coreTime>
                                    <docNumber>{item.DocNumber.Split('_').Last()}</docNumber>
                                    <gateSequence>{item.OtherValues?.GetValue("gateSequence").ToZeroDefault()}</gateSequence>
                                    <gateType>{gatetype}</gateType>
                                    <id>0</id>
                                    <operatorCode>{item.OperatorCode.ToSafeInt()}</operatorCode>
                                    <specialNumber>{item.SpecialNumber}</specialNumber>
                                    <optionalDescription>{item.OtherValues?.GetValue("optionalDescription")}</optionalDescription>
                                    <pursuitNumber>{item.DocNumber.Split('_').Last()}</pursuitNumber>
                                    <rrn>{item.OtherValues?.GetValue("rrn")}</rrn>
                                    <sideAccountNumber>{item.OtherValues?.GetValue("sideAccountNumber")}</sideAccountNumber>
                                    <sideCardNumber>{item.OtherValues?.GetValue("sideCardNumber").ToZeroDefault()}</sideCardNumber>
                                    <sideImd>{item.OtherValues?.GetValue("sideImd").ToZeroDefault()}</sideImd>
                                    <sideName>{item.OtherValues?.GetValue("sideName")}</sideName>
                                    <sideNationalCode>{item.SideNationalCode.ToZeroDefault()}</sideNationalCode>
                                    <terminalNumber>{item.OtherValues?.GetValue("terminalNumber")}</terminalNumber>
                                    <transactionDate>{item.TransactionDate?.ToSafeSepahDate().ToZeroDefault()}</transactionDate>
                                    <transactionDescriptionCode>{tranDesc}</transactionDescriptionCode>
                                    <transactionTime>{item.TransactionTime?.Replace(":", "").Replace(".", "").Substring(0, 6).ToZeroDefault()}</transactionTime>
                                 </return>";

                    returnList.Append(returnItem);

                }

                sepahResult = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <S:Header>
                                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHXABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMgAhd2VibG9naWMuYXBwLlN0YXRlbWVudEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzA0MjcuMTU3ACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDkyMC4zMjYAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAA</WorkContext>
                                   </S:Header>
                                   <S:Body>
                                      <ns0:getStatementByDateTimeResponse xmlns:ns0=""http://ws/"">
                                      {returnList} 
                                      </ns0:getStatementByDateTimeResponse>
                                   </S:Body>
                                </S:Envelope>";
            }
            return sepahResult;

        }

        private static string GetBadResponseString(ViewDepositTransactionsInfoVO item)
        {
            var res = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
               <S:Header>
                  <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTExLjMyNAAA</WorkContext>
               </S:Header>
               <S:Body>
                  <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                     <faultcode>ns0:Server</faultcode>
                     <faultstring>entities.GateException</faultstring>
                     <detail>
                        <ns0:GateException xmlns:ns0=""http://ws/"">
                           <description/>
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