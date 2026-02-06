using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;
using System;

namespace Mediator.ClientInfo.UnSuspendAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager,IBackendCacheService cacheService)
        {           
            try
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                var applicant = xmlElement.GetXmlPropValue("applicant");
                var iban = xmlElement.GetXmlPropValue("iban");
                var letterDate = xmlElement.GetXmlPropValue("letterDate");
                var letterNumber = xmlElement.GetXmlPropValue("letterNumber");
                var operatorCode = xmlElement.GetXmlPropValue("operatorCode");
                var reasonBlockAccount = xmlElement.GetXmlPropValue("reasonBlockAccount");
                var terminalNumber = xmlElement.GetXmlPropValue("terminalNumber");
                var transactionDate = xmlElement.GetXmlPropValue("transactionDate");
                var transactionTime =  xmlElement.GetXmlPropValue("transactionTime")?.PadLeft(6, '0');
                var traceNumber = xmlElement.GetXmlPropValue("traceNumber");

                if (string.IsNullOrWhiteSpace(iban) || string.IsNullOrWhiteSpace(letterDate) || string.IsNullOrWhiteSpace(transactionDate))
                    throw new MediatorException("Invalid data", 1038);

                if (string.IsNullOrWhiteSpace(iban) || string.IsNullOrWhiteSpace(letterDate) || string.IsNullOrWhiteSpace(transactionDate))
                    throw new MediatorException("Invalid data", 1038);

                if (string.IsNullOrWhiteSpace(reasonBlockAccount) || !Enum.IsDefined(typeof(SepahEnum), reasonBlockAccount))
                    throw new MediatorException("Invalid data", 1038);

                var reasonCoreBlockAccount = CoreEnum.otherBlockCause.ToString();
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                        <usecase name=""unSuspend-account"">
                                            <parameter key=""transactionDate"" value=""{transactionDate.AddSlashToDateString()}"" type=""constant""/>
                                            <parameter key=""transactionTime"" value=""{transactionTime.AddColonToTimeString()}"" type=""constant""/>
                                            <parameter key=""iban"" value=""{iban}"" type=""constant""/>
                                            <parameter key=""operatorCode"" value=""{operatorCode}"" type=""constant""/>
                                            <parameter key=""terminalNumber"" value=""{terminalNumber}"" type=""constant""/>
                                            <parameter key=""reasonBlockingAccount"" value=""{reasonCoreBlockAccount}"" type=""constant""/>
                                            <parameter key=""letterDate"" value=""{letterDate.AddSlashToDateString()}"" type=""constant""/>
                                            <parameter key=""letterNumber"" value=""{letterNumber}"" type=""constant""/>
                                            <parameter key=""applicant"" value=""{applicant}"" type=""constant""/>
                                            <parameter key=""traceNumber"" value=""{traceNumber}"" type=""constant""/>
                                         </usecase>
                                    </usecases>
                                </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;
            }
            catch (MediatorException mex)
            {
                logger.LogWarning(mex,mex.Message);
                var blockOrUnblockAccountInfoVOAccountVO = new BlockOrUnblockAccountInfoVO()
                {
                    ErrorMessage = mex.Message,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(blockOrUnblockAccountInfoVOAccountVO);
               
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Mediator.ClientInfo.UnSuspendAccount failed.",ex);
                var blockOrUnblockAccountInfoVOAccountVO = new BlockOrUnblockAccountInfoVO()
                {
                    ErrorMessage = ex.Message,
                    RsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = GetBadResponseString(blockOrUnblockAccountInfoVOAccountVO);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dynamic serializedResult = null;
            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<BlockOrUnblockAccountInfoVO>());

            var resultMessage = string.Empty;
            switch (serializedResult)
            {
                case BlockOrUnblockAccountInfoVO result:
                    resultMessage = await CreateSepahResult(result, requestManager);
                    break;
                case GeneralVO result:
                    var blockOrUnblockAccountInfoVo = new BlockOrUnblockAccountInfoVO()
                    {
                        ResponseDateTime = result.responseDateTime,
                        ErrorMessage = result.errorMessage,
                        RsCode = "UNSUCCESSFUL"
                    };
                    resultMessage = GetBadResponseString(blockOrUnblockAccountInfoVo);
                    break;
            }

            dispatcherMessage.EndPointResponse = resultMessage;
            dispatcherMessage.ContentType = "text/xml";
        }

        private async Task<string> CreateSepahResult(BlockOrUnblockAccountInfoVO serializedResult, IRequestManager requestManager)
        {
            var message = await requestManager.GetThirdPartyResultMessages("Core", serializedResult.RsCode);

            var tempResult= $@"<dbSchemaType></dbSchemaType>
                                  <description>{serializedResult.ErrorMessage}</description>
                                  <errorCode>{message.RsCode}</errorCode>";
            if (serializedResult.RsCode == "DE_01")
                tempResult =$@"<errorCode>SUCCESSFUL</errorCode>";

            var sepahResult = $@"
                            <S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                <S:Header>
                                    <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHTABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3AAA=</WorkContext>
                                </S:Header>
                                <S:Body>
                                    <ns0:unSuspendAccountResponse xmlns:ns0=""http://ws/"">
                                        <return>
                                        {tempResult}   
                                        </return>
                                    </ns0:unSuspendAccountResponse>
                                </S:Body>
                            </S:Envelope>";
            return sepahResult;

        }

        private static string GetBadResponseString(BlockOrUnblockAccountInfoVO item)
        {
            var exceptionDate = item?.ResponseDateTime?.Replace("/", "").Substring(0, 8);
            var exceptionTime = item?.ResponseDateTime?.Substring(11).Replace(":", "").Replace(".", "");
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
                                       <description>{item.ErrorMessage}</description>
                                       <errorCode>12012</errorCode>
                                       <errorMessage>{item.ErrorMessage}</errorMessage>
                                       <exceptionDate>{exceptionDate}</exceptionDate>
                                       <exceptionTime>{exceptionTime}</exceptionTime>
                                       <refId/>
                                    </ns0:GateException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";
            return res;
        }
    }
    public enum SepahEnum
    {
        INSTALLMENTS_DELAYED,
        LOAN_BAIL,
        EXECUTION_RULE,
        PERSONAL_REQUEST,
        OTHERS
    }

    public enum CoreEnum
    {
        otherBlockCause,
    }

}
