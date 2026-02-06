using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.CIF.GetCustomerCardList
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
                }
                else
                {
                    var mediatorOptions = dispatcherMessage.ApiOptions;
                    var username = mediatorOptions["CMSHttpUsername"];
                    var password = mediatorOptions["CMSHttpPassword"];

                    Dictionary<string, string> queryStrings = new Dictionary<string, string>()
                {
                   {"serviceName","getCustomerCards"},
                   {"userName", username},
                   {"password",password},
                   { "customerNos",dispatcherMessage.Client.CIFNickname},
                   {"loadCustomerDeposits","true" }
                };
                    dispatcherMessage.EndPointModel.QueryStrings = queryStrings;
                    dispatcherMessage.ContentType = "text/xml";
                }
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
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                dispatcherMessage.ContentType = "application/xml";
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            if (string.IsNullOrWhiteSpace(endPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1443);
                message.EnMessage = "UNSUCCESSFUL";
                var result = FillFailedTemplateResult(message);
                dispatcherMessage.EndPointResponse = result;
            }
            else
            {
                try
                {
                    var serializer = new XmlSerializer(typeof(CardListVO));
                    CardListVO cardVoList;

                    using (TextReader reader = new StringReader(dispatcherMessage.EndPointResponse))
                    {
                        cardVoList = (CardListVO)serializer.Deserialize(reader);
                    }

                    if (cardVoList.RsCode == "Success")
                    {
                        if (cardVoList.Cards.CardVO.Count == 0)
                        {
                            if (dispatcherMessage.MediatorNamespace.Contains("Mediator.CIF.GetCustomerCardList")
                            && dispatcherMessage.MediatorNamespace.Contains("Mediator.CIF.GetCustomerAccounts")
                            && dispatcherMessage.MediatorNamespace.Contains("Mediator.CIF.GetCustomerAccFilInfo"))
                                dispatcherMessage.SetExtraValue("MEDIATOR.CIF.GETCUSTOMERCARDLIST", "");
                            else
                                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(await requestManager.GetResultMessageByRsCode(0));
                        }
                        else
                        {
                            dispatcherMessage.EndPointResponse = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <S:Header>
                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAIdABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAIXdlYmxvZ2ljLmFwcC5BU01hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjg4OQAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                        </S:Header>
                        <S:Body>
                            <ns0:getCustomerCardListResponse xmlns:ns0=""http://ws.sepah.com/"">
                                {InnerSepahXmlCreator(cardVoList.Cards.CardVO)}
                            </ns0:getCustomerCardListResponse>
                        </S:Body>
                        </S:Envelope>";
                            dispatcherMessage.SetExtraValue("MEDIATOR.CIF.GETCUSTOMERCARDLIST", cardVoList.Cards.CardVO.ToSafeJson());
                        }
                    }
                    else
                        dispatcherMessage.EndPointResponse = FillFailedTemplateResult(await requestManager.GetResultMessageByRsCode(0));
                }
                catch (Exception e)
                {
                    logger.MediatorOutFlowCatch(e.Message, e);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(await requestManager.GetResultMessageByRsCode(0));
                }
            }
            dispatcherMessage.FlowState = true;
            dispatcherMessage.ContentType = "text/xml";
        }
        private static bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg0"));
        }
        private static string FillFailedTemplateResult(Message message, GeneralVO model = null)
        {
            return
                $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                   <S:Header>
                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAA</WorkContext>
                   </S:Header>
                   <S:Body>
                      <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                         <faultcode>ns0:Server</faultcode>
                         <faultstring>com.sepah.entities.model.GateException</faultstring>
                         <detail>
                            <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                               <description>{message.FaMessage}</description>
                               <errorCode>UNKNOWN_ERROR</errorCode>
                            </ns0:GateException>
                         </detail>
                      </ns0:Fault>
                   </S:Body>
                </S:Envelope>";

        }

        private string InnerSepahXmlCreator(List<CardVO> cards)
        {
            var innerTempResult = string.Empty;
            foreach (var card in cards)
            {
                var accNum = card.MainDepositNumber?.Replace(".", "");
                innerTempResult +=
                        $@"<return>
                            <accountList>
                                <accNum>{accNum}</accNum>
                                <accountType>{AccountTypeMapper(card.AccountType)}</accountType>
                            </accountList>
                            <cardNum>{card.CardPAN}</cardNum>
                        </return>";

            }
            return innerTempResult;
        }

        private string AccountTypeMapper(string sepahAccountType)
        {
            switch (sepahAccountType)
            {
                case "0": return "KOOTAH_MODDAT_ABER_BANK";
                case "1": return "KOOTAH_MODDAT_ABER_BANK";
                case "2": return "KOOTAH_MODDAT_ABER_BANK";
                case "3": return "KOOTAH_MODDAT_ABER_BANK";
                case "4": return "KOOTAH_MODDAT_ABER_BANK";
                case "5": return "KOOTAH_MODDAT_ABER_BANK";
                case "6": return "KOOTAH_MODDAT_ABER_BANK";
                case "7": return "KOOTAH_MODDAT_ABER_BANK";
                case "8": return "KOOTAH_MODDAT_ABER_BANK";
                case "9": return "KOOTAH_MODDAT_ABER_BANK";
                default: return "KOOTAH_MODDAT_ABER_BANK";
            }
        }
    }
}
