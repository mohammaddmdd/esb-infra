using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using System.IO;
using System.Xml.Linq;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;
using System.Text;
using System.Globalization;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.SepahWebServiceGate.GetAccountTransactionByCount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

                var bodyBytes = dispatcherMessage.BodyBytes;
                var stream = new MemoryStream(bodyBytes);
                var element = XElement.Load(stream);
                var accNum = element.Descendants().Single(n => n.Name == "arg2").Value;
                var count = element.Descendants().Single(n => n.Name == "arg3").Value;
                var range = mediatorOptions["GetAccountTransactionByCount"].ToSafeInt();

                var fromDateTime = PersianDateTimeHelper.Now.AddDays(range);
                var year = PersianDateTimeHelper.Now.Year;
                var fromDate = fromDateTime.Year == year ?
                    fromDateTime.ToString("yyyy/MM/dd") :
                    $"{year}/01/01";

                var toDate = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                        <usecase name=""view-deposit-transactions-by-account-number"">
                        <parameter key=""UID"" value=""{Guid.NewGuid().ToString().Replace("-", "")}"" type=""constant""/>
                        <parameter key=""accountNumber"" value=""{accNum}"" type=""constant""/>
                        <parameter key=""fromDate"" value=""{fromDate}"" type=""constant""/>
                        <parameter key=""toDate"" value=""{toDate}"" type=""constant""/>
                        <parameter key=""fromTime"" value="""" type=""constant""/>
                        <parameter key=""toTime"" value="""" type=""constant""/>
                        <parameter key=""resultCount"" value=""{count}"" type=""constant""/>
                        </usecase>
                        </usecases>
                        </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;
            }
            catch (MediatorException mex)
            {
                throw mex;
            }

            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhanledInflowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = GenerateErrorMessage(message.EnMessage);
                dispatcherMessage.ContentType = "application/xml";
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
                  .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<list>());

                var resultMessage = string.Empty;
                switch (serializedResult)
                {
                    case list result:
                        resultMessage = await CreateSepahResponse(result, requestManager);
                        break;
                    case GeneralVO result:
                        resultMessage = GenerateErrorMessage(result.errorMessage);
                        break;
                }

                dispatcherMessage.EndPointResponse = resultMessage;
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                dispatcherMessage.EndPointResponse = GenerateErrorMessage(ex.Message);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            }
        }

        private static async Task<string> CreateSepahResponse(list result, IRequestManager requestManager)
        {
            if (result.ViewDepositTransactionsInfoVOList.Length == 1 &&
                string.IsNullOrWhiteSpace(result.ViewDepositTransactionsInfoVOList.First().bed) &&
                string.IsNullOrWhiteSpace(result.ViewDepositTransactionsInfoVOList.First().bes))
            {
                return GenerateErrorMessage(result.ViewDepositTransactionsInfoVOList.FirstOrDefault()?.errorMessage);
            }

            var resultString = new StringBuilder();
            resultString.Append($@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <S:Header><WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHXABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMgAhd2VibG9naWMuYXBwLlN0YXRlbWVudEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzA0MjcuMTU3ACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDkyMC4zMjYAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAA</WorkContext></S:Header>
                                   <S:Body>
                                      <ns0:getAccountTransactionByCountResponse xmlns:ns0=""http://ws.sepah.com/"">");
            int operatorCode;
            string tranDesc;
            foreach (var item in result.ViewDepositTransactionsInfoVOList)
            {
                operatorCode = item.operatorCode.ToZeroDefault().ToSafeInt();
                tranDesc = !string.IsNullOrEmpty(item.bed) ? "ENTEGHAL" : !string.IsNullOrEmpty(item.bes) ? "VARIZ" : await requestManager.CoreStatementMappings(item.transactionDescriptionCode);
                resultString.Append($@"<return>
                                    <accountNumber>{item.accountNumber.Replace(".", "")}</accountNumber>
                                    <acquireCode>{item.otherValues.GetValue("acquireCode").ToSafeNullEmpty("")}</acquireCode>
                                    <acquireName>{item.otherValues.GetValue("acquireName").ToSafeNullEmpty("")}</acquireName>
                                    <acquirerImd>{item.otherValues.GetValue("acquirerImd").ToZeroDefault()}</acquirerImd>
                                    <balanceAmount>{item.balanceAmount.ToZeroDefault()}</balanceAmount>
                                    <bed>{item.bed.ToZeroDefault()}</bed>
                                    <bes>{item.bes.ToZeroDefault()}</bes>
                                    <cardNumber>{item.otherValues.GetValue("cardNumber").ToZeroDefault()}</cardNumber>
                                    <coreDate>{item.otherValues.GetValue("coreDate").ToSafeSepahDate().ToZeroDefault()}</coreDate>
                                    <coreTime>{item.otherValues.GetValue("coreTime").Replace(":", "").Replace(".", "").Substring(0, 6)}</coreTime>
                                    <docNumber>{item.docNumber.Split('_').Last()}</docNumber>
                                    <gateSequence>{item.otherValues.GetValue("gateSequence").ToZeroDefault()}</gateSequence>
                                    <gateType>INTERNET</gateType>
                                    <id>0</id>
                                    <specialNumber>{item.specialNumber}</specialNumber>
                                    <operatorCode>{operatorCode}</operatorCode>
                                    <optionalDescription>{item.otherValues.GetValue("optionalDescription")}</optionalDescription>
                                    <pursuitNumber>{item.docNumber.Split('_').Last()}</pursuitNumber>
                                    <rrn>{item.otherValues.GetValue("rrn").ToSafeNullEmpty("")}</rrn>
                                    <sideAccountNumber>{item.otherValues.GetValue("sideAccountNumber")}</sideAccountNumber>
                                    <sideCardNumber>{item.otherValues.GetValue("sideCardNumber").ToZeroDefault()}</sideCardNumber>
                                    <sideImd>{item.otherValues.GetValue("sideImd").ToZeroDefault()}</sideImd>
                                    <sideName>{item.otherValues.GetValue("sideName")}</sideName>
                                    <sideNationalCode>{item.sideNationalCode.ToZeroDefault()}</sideNationalCode>
                                    <terminalNumber>{item.otherValues.GetValue("terminalNumber")}</terminalNumber>
                                    <transactionDate>{item.transactionDate.ToSafeSepahDate().ToZeroDefault()}</transactionDate>
                                    <transactionDescriptionCode>{tranDesc}</transactionDescriptionCode>
                                    <transactionTime>{item.transactionTime.Replace(":", "").Replace(".", "").Substring(0, 6)}</transactionTime>
                                 </return>");
            }
            resultString.Append($@"</ns0:getAccountTransactionByCountResponse>
                                   </S:Body>
                                </S:Envelope>");
            return resultString.ToString();
        }

        private static string GenerateErrorMessage(string errorMessage)
        {
            var datetime = DateTime.Now;
            var pc = new PersianCalendar();
            var exceptionDate = $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
            var exceptionTime = $"{pc.GetHour(datetime).ToString().PadLeft(2, '0')}{pc.GetMinute(datetime).ToString().PadLeft(2, '0')}{pc.GetSecond(datetime).ToString().PadLeft(2, '0')}";
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAImACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjUuNjIwACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzYAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                 <faultcode>ns0:Server</faultcode>
                                 <faultstring>general.exceptions.GlobalException</faultstring>
                                 <detail>
                                    <ns0:GlobalException xmlns:ns0=""http://ws.sepah.com/"">
                                       <description>{(string.IsNullOrWhiteSpace(errorMessage) ? "خطای داخلی سیستم بانکی" : errorMessage)}</description>
                                       <errorCode>UNSUCCESSFUL</errorCode>
                                       <exceptionDate>{exceptionDate}</exceptionDate>
                                       <exceptionTime>{exceptionTime}</exceptionTime>
                                       <exceptionType/>
                                       <refId/>
                                    </ns0:GlobalException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";
        }
    }
}
