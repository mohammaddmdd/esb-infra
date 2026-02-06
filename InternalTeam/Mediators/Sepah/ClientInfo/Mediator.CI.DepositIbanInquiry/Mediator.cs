using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using System.IO;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.CI.DepositIbanInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var content = dispatcherMessage.GetExtraValue<string>(dispatcherMessage.GetMediatorName());
                string destinationIban = string.IsNullOrEmpty(content)
                    ? XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes)).GetXmlPropValue("destinationIBAN")
                    : content.JsonDeserialize<RequestModel>()?.DestinationIBAN;

                if (!string.IsNullOrWhiteSpace(destinationIban))
                {
                    var mediatorOptions = dispatcherMessage.ApiOptions;
                    string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                    string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                    string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                    var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                    
                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                               <list>
                                   <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{ currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                                       <usecase usePattern=""true"" pattern=""deposit-iban-inquiry-send.txt"" subsystem=""deposit"" name=""deposit-iban-inquir-send"">
                                           <request no=""1"">
                                               <parameter key=""isGovernmentAccount"" value=""False"" type=""constant"" />
                                               <parameter key=""depositIBAN"" value=""{destinationIban}"" type=""constant"" />
                                               <parameter key=""bankId"" value="" select b.id from Bank b where b.swiftCode ='BKMTIRTHXXX'"" type=""query"" />
                                               <parameter key=""printErrorInResultPage"" value=""false"" type=""constant"" />
                                               <parameter key=""inquiryAmount"" value="""" type=""constant"" />
                                               <parameter key=""billIdentification"" value="""" type=""constant"" />
                                           </request>
                                           <request no=""2"">
                                               <parameter key=""depositIBAN"" value=""{destinationIban}"" type=""constant"" />
                                           </request>
                                       </usecase>
                                   </usecases>
                               </list>";
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                }
                else
                {
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult((await requestManager.GetResultMessageByRsCode(1038)).FaMessage);
                    dispatcherMessage.ContentType = "text/xml;charset=utf-8";
                    dispatcherMessage.FlowState = false;
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message);
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult((await requestManager.GetResultMessageByRsCode(1038)).FaMessage);
                dispatcherMessage.ContentType = "text/xml;charset=utf-8";
                dispatcherMessage.FlowState = false;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            Message message;
            dynamic serializedResult = null;
            string result;
            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<Response>());

            if (serializedResult is Response castModel)
            {
                message = await requestManager.GetThirdPartyResultMessages("Core", castModel.rsCode);
                if (message.RsCode == 1)
                {
                    result =SuccessResult.Set(message, castModel).ToJson();
                    dispatcherMessage.ContentType = "application/json";
                    dispatcherMessage.SetExtraValue("ibanInfoMediator.CI.WithdrawFreeWayTolls".ToUpperInvariant(), result);
                }
                else
                {
                    result = FillFailedTemplateResult(message.FaMessage);
                    dispatcherMessage.ContentType = "text/xml;charset=utf-8";
                    dispatcherMessage.FlowState = false;
                }                
            }
            else
            {
                var generalModel = serializedResult as GeneralVO;                
                result = FillFailedTemplateResult(generalModel.errorMessage);
                dispatcherMessage.ContentType = "text/xml;charset=utf-8";
                dispatcherMessage.FlowState = false;
            }            
            dispatcherMessage.EndPointResponse = result;                        
        }

        private static string FillFailedTemplateResult(string message)
        {
            var res = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIpABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAAA==</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                 <faultcode>ns0:Server</faultcode>
                                 <faultstring>entities.GateException</faultstring>
                                 <detail>
                                    <ns0:GateException xmlns:ns0=""http://ws/"">
                                       <description>{message}</description>
                                       <errorCode>12012</errorCode>
                                       <errorMessage>{message}</errorMessage>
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
