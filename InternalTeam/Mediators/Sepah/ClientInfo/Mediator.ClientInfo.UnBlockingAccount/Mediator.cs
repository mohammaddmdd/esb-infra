using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;

namespace Mediator.ClientInfo.UnBlockingAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));            

            if (IsBadRequest(xmlElement))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                dispatcherMessage.ContentType = "text/xml";
            }
            else
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;

                dispatcherMessage.X_Www_Form_Urlencoded_Content = FillRequestXml(mediatorOptions, xmlElement);                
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
                message.EnMessage = "UNSUCCESSFUL";
                result = FillFailedTemplateResult(message);
            }
            else
            {
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<BlockOrUnblockAccountInfoVO>());

                if (serializedResult is BlockOrUnblockAccountInfoVO castModel)
                {                    
                    var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.RsCode);
                    var rsCode = castModel.RsCode.ToLower();
                    if (rsCode == "de_01")
                    {
                        result = FillSuccessTemplateResult();
                    }
                    else
                    {
                        result = FillFailedTemplateResult(message);
                    }
                }
                else
                {
                    var generalModel = (serializedResult as GeneralVO);
                    result = FillFailedTemplateResult(generalModel);
                }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "text/xml";
        }
        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateIndex")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateType")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userName")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userPassword")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("sequence")) ||
                   model.GetXmlPropValue("sequence")?.Length > 8 ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("applicant")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("iban")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("letterDate")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("letterNumber")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("operatorCode")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("reasonBlockAccount")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("terminalNumber")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("transactionDate")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("traceNumber")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("transactionTime"));

        }
        private string FillFailedTemplateResult(GeneralVO model = null)
        {

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
   <S:Header>
      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHTABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODAyMTAuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNzMwLjMwOAAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc2AAA=</WorkContext>
   </S:Header>
   <S:Body>
      <ns0:partialUnBlockingAccountResponse xmlns:ns0=""http://ws/"">
         <return>
            <dbSchemaType>HOST</dbSchemaType>
            <description>{model.errorMessage}</description>
            <errorCode>UNSUCCESSFUL</errorCode>
         </return>
      </ns0:partialUnBlockingAccountResponse>
   </S:Body>
</S:Envelope>";
        }
        private string FillFailedTemplateResult(Message model)
        {

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
   <S:Header>
      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHTABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODAyMTAuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNzMwLjMwOAAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc2AAA=</WorkContext>
   </S:Header>
   <S:Body>
      <ns0:partialUnBlockingAccountResponse xmlns:ns0=""http://ws/"">
         <return>
            <dbSchemaType>HOST</dbSchemaType>
            <description>{model.EnMessage}</description>
            <errorCode>UNSUCCESSFUL</errorCode>
         </return>
      </ns0:partialUnBlockingAccountResponse>
   </S:Body>
</S:Envelope>";
        }
        private string FillRequestXml(Dictionary<string, string> mediatorOptions, XElement xmlElement)
        {
            var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var transactionTime = xmlElement.GetXmlPropValue("transactionTime").ToSafeString();
            if (transactionTime.Length < 6)
            {
                transactionTime = transactionTime.PadLeft(6, '0');
            }

            var sendingXml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""partial-unBlocking-account"">
            <parameter key=""transactionDate"" value=""{xmlElement.GetXmlPropValue("transactionDate").AddSlashToDateString()}"" type=""constant""/>
            <parameter key=""transactionTime"" value=""{transactionTime.AddColonToTimeString()}"" type=""constant""/>
            <parameter key=""iban"" value=""{xmlElement.GetXmlPropValue("iban")}"" type=""constant""/>
            <parameter key=""operatorCode"" value=""{xmlElement.GetXmlPropValue("operatorCode")}"" type=""constant""/>
            <parameter key=""terminalNumber"" value=""{xmlElement.GetXmlPropValue("terminalNumber")}"" type=""constant""/>
            <parameter key=""reasonBlockingAccount"" value=""{GetSuitableBlockingResaon(xmlElement.GetXmlPropValue("reasonBlockAccount"))}"" type=""constant""/>
            <parameter key=""letterDate"" value=""{xmlElement.GetXmlPropValue("letterDate").AddSlashToDateString()}"" type=""constant""/>
            <parameter key=""letterNumber"" value=""{xmlElement.GetXmlPropValue("letterNumber")}"" type=""constant""/>
            <parameter key=""applicant"" value=""{xmlElement.GetXmlPropValue("applicant")}"" type=""constant""/>
            <parameter key=""amount"" value=""{xmlElement.GetXmlPropValue("blockingAmount")}"" type=""constant""/>
            <parameter key=""traceNumber"" value=""{xmlElement.GetXmlPropValue("traceNumber")}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
            return sendingXml;
        }
        private string FillSuccessTemplateResult()
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
   <S:Header>
      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHTABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODAyMTAuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNzMwLjMwOAAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc2AAA=</WorkContext>
   </S:Header>
   <S:Body>
      <ns0:partialUnBlockingAccountResponse xmlns:ns0=""http://ws/"">
         <return>
            <errorCode>SUCCESSFUL</errorCode>
         </return>
      </ns0:partialUnBlockingAccountResponse>
   </S:Body>
</S:Envelope>";
        }
        private string GetSuitableBlockingResaon(string sepahBlockingReason)
        {
            string coreBlockingRason;
            if (
                sepahBlockingReason.ToUpper() == "INSTALLMENTS_DELAYED" ||
                sepahBlockingReason.ToUpper() == "LOAN_BAIL" ||
                sepahBlockingReason.ToUpper() == "EXECUTION_RULE" ||
                sepahBlockingReason.ToUpper() == "PERSONAL_REQUEST" ||
                sepahBlockingReason.ToUpper() == "OTHERS"
                )
            {
                coreBlockingRason = "otherBlockCause";
            }
            else
                coreBlockingRason = sepahBlockingReason;

            return coreBlockingRason;


        }
    }
}
