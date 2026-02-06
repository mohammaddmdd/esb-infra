using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mediator.CIF.GetCustomerAccounts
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
                    message.EnMessage = "UNSUCCESSFUL";
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                    dispatcherMessage.ContentType = "application/xml";
                }
                else
                {
                    var mediatorOptions = dispatcherMessage.ApiOptions;
                    var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                    var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                    var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                    var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                    var coreUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

                    // var client = await cacheService.GetClientAsync(dispatcherMessage.ApiKey);
                    var client = dispatcherMessage.Client;
                    var cifNickname = client.CIFNickname;
                    dispatcherMessage.EndPointModel.EndPointUri = coreUrl;
                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
                    <list>
                      <usecases username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                            <usecase name=""VIEW-CUSTOMERS-DEPOSITS-INFO"" subsystem=""deposit"" pattern=""view-customers-deposits-info.txt"">
                                <request no=""1""/>
                                <request no=""2""/>
                                <request no=""3"">
                                   <parameter key=""customerNumbers"" value=""{cifNickname}"" type=""constant""/>
                                   </request>
                            </usecase>
                        </usecases>
                    </list>";
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                }

            }
            catch(MediatorException mex)
            {
                throw mex; 
            }

            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhanledInflowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                dispatcherMessage.ContentType = "application/xml";
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var result = string.Empty;
                var endPointResponse = dispatcherMessage.EndPointResponse;
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<CustomerSetandCustomerVO>());

                switch (serializedResult)
                {
                    case CustomerSetandCustomerVO model:
                        {
                            if (model.CustomersDepositsVOs?.CustomersDepositsVO == null || !model.CustomersDepositsVOs.CustomersDepositsVO.Any())
                            {
                                var message = string.IsNullOrEmpty(model.RsCode) ? await requestManager.GetResultMessageByRsCode(0) : await requestManager.GetThirdPartyResultMessages("Core", model.RsCode);
                                result = FillFailedTemplateResult(message);
                                dispatcherMessage.FlowState = false;
                            }
                            else
                                dispatcherMessage.SetExtraValue("CustomersDepositsVO", model.CustomersDepositsVOs.CustomersDepositsVO.ToJson());
                            break;
                        }
                    case GeneralVO model:
                        {
                            var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                            message.EnMessage = "UNSUCCESSFUL";
                            result = FillFailedTemplateResult(message);
                            dispatcherMessage.FlowState = false;
                            break;
                        }
                }
                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "text/xml";

            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhanledOutFlowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                dispatcherMessage.FlowState = false;
            }
        }

        private static bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg0"));
        }
        private static string FillFailedTemplateResult(Message message)
        {
            var failedXml = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                        <S:Header>
                                         <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                                        </S:Header>
                                    <S:Body>
                                        <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                            <faultcode>ns0:Server</faultcode>
                                            <faultstring>com.sepah.entities.model.GateException</faultstring>
                                            <detail>
                                            <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                            <description>{message.FaMessage}</description>
                                            <errorCode>UNSUCCESSFUL</errorCode>
                                        </ns0:GateException>
                                     </detail>
                                     </ns0:Fault>
                                    </S:Body>
                                   </S:Envelope>";
            return failedXml;
        }




    }
}

