using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Polly;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.CI.CardInformationInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var content = dispatcherMessage.GetExtraValue<string>(dispatcherMessage.GetMediatorName());
                var sourceCardNumber = string.IsNullOrEmpty(content)
                    ? XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes)).GetXmlPropValue("sourceCardNumber")
                    : content.JsonDeserialize<RequestModel>()?.CardPan;

                if (!string.IsNullOrWhiteSpace(sourceCardNumber))
                {
                    var mediatorOptions = dispatcherMessage.ApiOptions;
                    var querystrings = new Dictionary<string, string>
                        {
                            {"serviceName","getCardInformation" },
                            {"userName",mediatorOptions["CMSHttpUsername"]},
                            {"password",mediatorOptions["CMSHttpPassword"]},
                            {"cardPAN", sourceCardNumber}
                        };

                    dispatcherMessage.EndPointModel.QueryStrings = querystrings;
                    dispatcherMessage.HttpMethod = HttpMethodType.Get;
                    dispatcherMessage.ContentType = "text/plain";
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
            string result;
            dynamic serializedResult = null;
            await Policy<dynamic>
            .Handle<InvalidOperationException>()
            .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>())
            .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CardInfoVO>());

            if (serializedResult is CardInfoVO response)
            {
                var message = await requestManager.GetThirdPartyResultMessages("cms", response.CmsRscodeKeyGenerator().Result);
                var correctResult = new
                {
                    response.Message,
                    message.RsCode,
                    response.CustomerFullName,
                    response.CardState,
                    response.MainAccountNumber,
                    response.AccountType,
                    NationalCode = response.Nin,
                    response.Address,
                    response.Mobile,
                    response.CardType,
                    response.InputData,
                    SubsidiaryAccountNumbers = response?.SubsidiaryAccountNumbers?.ToList()
                };
                result = new
                {
                    IsSuccess = message.RsCode == 1,
                    response.Message,
                    message.RsCode,
                    ResultData = correctResult,
                }.ToJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("getCardInfoMediator.CI.WithdrawFreeWayTolls".ToUpperInvariant(), result);
            }
            else
            {
                var generalModel = serializedResult as ResponseVO;
                result = FillFailedTemplateResult(generalModel.Message);
                dispatcherMessage.FlowState = false;
                dispatcherMessage.ContentType = "text/xml;charset=utf-8";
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
