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

namespace Mediator.CoreCif.GetStatementByDate
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var stream = new MemoryStream(dispatcherMessage.BodyBytes);
                var element = XElement.Load(stream);

                var accountType = element.Descendants().Single(n => n.Name == "arg1").Value;
                var accNum = element.Descendants().Single(n => n.Name == "arg2").Value;
                var fromDate = element.Descendants().Single(n => n.Name == "arg3").Value?.AddSlashToDateString();
                var toDate = element.Descendants().Single(n => n.Name == "arg4").Value?.AddSlashToDateString();
                var uId = Guid.NewGuid().ToString().Replace("-", string.Empty);
                var accountTypeCode = await requestManager.SepahAccountTypeMappings(accountType);

                if (accountType != "OTHER" && accountTypeCode == "0")
                    throw new Exception("Invalid AccountType");

                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                string coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""view-deposit-transactions-by-account-number"">
                                <parameter key=""UID"" value=""{uId}"" type=""constant""/>
                                <parameter key=""accountNumber"" value=""{accNum}"" type=""constant""/>
                                <parameter key=""fromDate"" value=""{fromDate}"" type=""constant""/>
                                <parameter key=""toDate"" value=""{toDate}"" type=""constant""/>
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
                logger.MediatorInFlowCatch("Mediator.CoreCif.GetStatementByDate failed.", ex);
                var viewDepositTransactionsInfoVo = new ViewDepositTransactionsInfoVO()
                {
                    ErrorMessage = ex.Message,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(viewDepositTransactionsInfoVo);
                dispatcherMessage.FlowState = false;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string endPointResponse = dispatcherMessage.EndPointResponse.ToString();
                dynamic serializedResult = null;

                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<List>());

                string resultMessage = string.Empty;
                switch (serializedResult)
                {
                    case List result:
                        resultMessage = await CreateSepahResult(result, requestManager);
                        break;
                    case GeneralVO result:
                        var viewDepositTransactionsInfoVo = new ViewDepositTransactionsInfoVO()
                        {
                            ResponseDateTime = result.responseDateTime,
                            ErrorMessage = result.errorMessage,
                            RsCode = "UNSUCCESSFUL"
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
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(viewDepositTransactionsInfoVo);
                dispatcherMessage.FlowState = false;
            }
        }

        private async Task<string> CreateSepahResult(List serializedResult, IRequestManager requestManager)
        {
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
                    viewDepositTransactionsInfoVo.RsCode = "NOT_EXIST_RECORD";
                    viewDepositTransactionsInfoVo.ErrorMessage = "موردی یافت نشد";
                }
                else
                {
                    viewDepositTransactionsInfoVo.RsCode = "UNSUCCESSFUL";
                    viewDepositTransactionsInfoVo.ErrorMessage = serializedResult.ViewDepositTransactionsInfoVOList[0].ErrorMessage;
                }
                sepahResult = GetBadResponseString(viewDepositTransactionsInfoVo);
            }
            else
            {
                var returnList = new StringBuilder();
                string tranDesc;
                string returnItem;
                foreach (var item in serializedResult.ViewDepositTransactionsInfoVOList)
                {
                    var gatetype = item?.OtherValues?.GetValue("gateType").ToSafeNullEmpty("INTRANET");
                    if (!Enum.IsDefined(typeof(GateType), gatetype))
                        gatetype = "INTRANET";

                    tranDesc = !string.IsNullOrEmpty(item.Bed) ? "ENTEGHAL" : !string.IsNullOrEmpty(item.Bes) ? "VARIZ" : await requestManager.CoreStatementMappings(item.TransactionDescriptionCode);
                     returnItem = $@"<return>
                            <accountNumber>{item?.AccountNumber.ToSafeNullEmpty("0").Replace(".", "")}</accountNumber>
                            <acquireCode>{item?.OtherValues?.GetValue("acquireCode").ToSafeNullEmpty("")}</acquireCode>
                            <acquireName>{item?.OtherValues?.GetValue("acquireName").ToSafeNullEmpty("")}</acquireName>
                            <acquirerImd>{item?.OtherValues?.GetValue("acquirerImd").ToSafeNullEmpty("0")}</acquirerImd>
                            <balanceAmount>{item?.BalanceAmount.ToSafeNullEmpty("0")}</balanceAmount>
                            <bed>{item?.Bed.ToSafeNullEmpty("0")}</bed>
                            <bes>{item?.Bes.ToSafeNullEmpty("0")}</bes>
                            <cardNumber>{item?.OtherValues?.GetValue("cardNumber").ToSafeNullEmpty("0")}</cardNumber>
                            <coreDate>{item?.OtherValues?.GetValue("coreDate")?.Replace("/", "").Substring(0, 8).ToSafeNullEmpty("0")}</coreDate>
                            <coreTime>{item?.OtherValues?.GetValue("coreTime")?.Replace(":", "").Replace(".", "").Substring(0, 6).ToSafeNullEmpty("0")}</coreTime>
                            <docNumber>{item.DocNumber.Split('_').Last().ToZeroDefault()}</docNumber>
                            <gateSequence>{item?.OtherValues?.GetValue("gateSequence").ToSafeNullEmpty("0")}</gateSequence>
                            <gateType>{gatetype}</gateType>
                            <id>0</id>
                            <specialNumber>{item.SpecialNumber.ToSafeNullEmpty("")}</specialNumber>
                            <operatorCode>{item.OperatorCode.ToSafeInt()}</operatorCode>
                            <optionalDescription>{item?.OtherValues?.GetValue("optionalDescription").ToSafeNullEmpty("")}</optionalDescription>
                            <pursuitNumber>{item.DocNumber.Split('_').Last().ToZeroDefault()}</pursuitNumber>
                            <rrn>{item?.OtherValues?.GetValue("rrn").ToSafeNullEmpty("")}</rrn>
                            <sideAccountNumber>{item?.OtherValues?.GetValue("sideAccountNumber").ToSafeNullEmpty("")}</sideAccountNumber>
                            <sideCardNumber>{item?.OtherValues?.GetValue("sideCardNumber").ToSafeNullEmpty("0")}</sideCardNumber>
                            <sideImd>{item?.OtherValues?.GetValue("sideImd").ToSafeNullEmpty("0")}</sideImd>
                            <sideName>{item?.OtherValues?.GetValue("sideName").ToSafeNullEmpty("")}</sideName>
                            <sideNationalCode>{item.SideNationalCode.ToSafeNullEmpty("0")}</sideNationalCode>
                            <terminalNumber>{item?.OtherValues?.GetValue("terminalNumber").ToSafeNullEmpty("")}</terminalNumber>
                            <transactionDate>{item?.TransactionDate?.Replace("/", "").Substring(0, 8).ToSafeNullEmpty("0")}</transactionDate>
                            <transactionDescriptionCode>{tranDesc}</transactionDescriptionCode>
                            <transactionTime>{item?.TransactionTime?.Replace(":", "").Replace(".", "").Substring(0, 6).ToSafeNullEmpty("0")}</transactionTime>
                        </return>";

                    returnList.Append(returnItem);

                }

                sepahResult = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <S:Header>
                                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHXABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMgAhd2VibG9naWMuYXBwLlN0YXRlbWVudEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzA0MjcuMTU3ACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDkyMC4zMjYAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAA</WorkContext>
                                   </S:Header>
                                   <S:Body>
                                      <ns0:getAccountTransactionByDateToDateResponse xmlns:ns0=""http://ws.sepah.com/"">
                                      {returnList} 
                                      </ns0:getAccountTransactionByDateToDateResponse>
                                   </S:Body>
                                </S:Envelope>";
            }
            return sepahResult;
        }

        private static string GetBadResponseString(ViewDepositTransactionsInfoVO item)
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
                                       <description>{(string.IsNullOrWhiteSpace(item?.ErrorMessage) ? "خطای داخلی سیستم بانکی" : item.ErrorMessage)}</description>
                                       <errorCode>{item?.RsCode}</errorCode>
                                       <exceptionDate>{exceptionDate}</exceptionDate>
                                       <exceptionTime>{exceptionTime}</exceptionTime>
                                       <exceptionType>APPLICATION</exceptionType>
                                       <refId/>
                                    </ns0:GlobalException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";
            return res;
        }
    }
}
