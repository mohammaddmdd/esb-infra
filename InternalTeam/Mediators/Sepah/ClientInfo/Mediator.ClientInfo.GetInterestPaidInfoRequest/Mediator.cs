using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mediator.ClientInfo.GetInterestPaidInfoRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));

            if (IsBadRequest(xmlElement))
            {
                var message = await requestManager.GetResultMessageByRsCode(1443);
                dispatcherMessage.EndPointResponse = FillFaieldTemplateResult(message.FaMessage, message.RsCode);
                dispatcherMessage.ContentType = "text/xml";
            }
            else
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                                                        <list version=""2"">
                                                                            <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                                                <usecase name=""get-interest-paid-info"">
                                                                                    <parameter key=""IBAN"" value=""{xmlElement.GetXmlPropValue("iban")}"" type=""constant""/>
                                                                                    <parameter key=""fromDate"" value=""{xmlElement.GetXmlPropValue("dateFrom").AddSlashToDateString()}"" type=""constant""/>
                                                                                    <parameter key=""toDate"" value=""{xmlElement.GetXmlPropValue("dateTo").AddSlashToDateString()}"" type=""constant""/>
                                                                                </usecase>
                                                                            </usecases>
                                                                        </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            string result;
            if (string.IsNullOrWhiteSpace(endPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1443);
                result = FillFaieldTemplateResult(message.FaMessage, message.RsCode);
            }
            else
            {
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<InterestPaidInfoVO>());

                if (serializedResult is InterestPaidInfoVO castModel)
                {
                    if (castModel.RsCode == "DE_01")
                    {
                        var oldAccountTypeNumber = castModel.OtherValues.Entry.String.LastOrDefault();
                        var accountTypeIndex = 0;
                        if (!string.IsNullOrWhiteSpace(oldAccountTypeNumber))
                            if (!int.TryParse(oldAccountTypeNumber, out accountTypeIndex))
                                StaticLogger.Logger.Warning("Invalid account type");

                        var accountType = accountTypeIndex.GetAccountTypeValue();
                        result = FillSuccessTemplateResult(castModel.AccountBenefitResList, accountType);
                    }
                    else
                    {
                        result = FillFaieldTemplateResult(castModel.ErrorMessage, castModel.RsCode.ToSafeInt());
                    }
                }
                else
                {
                    var generalModel = (serializedResult as GeneralVO);
                    result = FillFaieldTemplateResult(generalModel.errorMessage, generalModel.rsCode.ToSafeInt());
                }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "text/xml";
        }
        private static bool IsBadRequest(XElement model)
        {

            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("userName")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userPassword")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("iban")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("dateFrom")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("dateTo"));

        }
        private string FillFaieldTemplateResult(string message, int errorCode)
        {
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
                                   <exceptionDate>{GetDate(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"))}</exceptionDate>
                                   <exceptionTime>{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff").Split(' ')[1].Replace(":", "").Replace(".", "")}</exceptionTime>
                                   <refId/>
                                </ns0:GateException>
                             </detail>
                          </ns0:Fault>
                       </S:Body>
                    </S:Envelope>";
        }
        private static int GetDate(string date)
        {
        var persianCalendar = new PersianCalendar();

        var transDate = date.Split(' ')[0].Split('/');

            var datetime = new DateTime(transDate[0].ToSafeInt(), transDate[1].ToSafeInt(), transDate[2].ToSafeInt());

            return (persianCalendar.GetYear(datetime).ToString().PadLeft(2, '0') +
                       persianCalendar.GetMonth(datetime).ToString().PadLeft(2, '0') +
                       persianCalendar.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')).ToSafeInt();
        }
        private static string FillSuccessTemplateResult(AccountBenefitResList modelList, string accountType)
        {
            var result = new StringBuilder();
            result.Append($@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                               <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIpABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAAA==</WorkContext>
                               </S:Header>
                               <S:Body>
                               <ns0:getInterestPaidInfoResponse xmlns:ns0=""http://ws/"">");
            foreach (var model in modelList.AccountBenefitResVO)
            {
                result.Append($@"<return>
                                <accNum>{model.AccNum.Replace(".", "")}</accNum>
                                <accountType>{accountType}</accountType>
                                <iban>{model.IBAN}</iban>
                                <interestAmount>{model.InterestAmount.ToZeroDefault()}</interestAmount>
                                <payDate>{model.PayDate.Replace("/", "").ToZeroDefault()}</payDate>
                             </return>");
            }
            result.Append($@"</ns0:getInterestPaidInfoResponse>
                       </S:Body>
                    </S:Envelope>");
            return result.ToString();
        }
    }
}
