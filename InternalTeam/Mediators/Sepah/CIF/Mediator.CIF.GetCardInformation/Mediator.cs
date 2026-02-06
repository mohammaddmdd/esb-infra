using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
namespace Mediator.CIF.GetCardInformation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                string cardNumber;

                var mainMediator = dispatcherMessage.MediatorNamespaces.FirstOrDefault(x => x != "Mediator.CIF.IsValidAuthenticate" && x != "Mediator.CIF.IsValidAccountNumber");
                switch (mainMediator)
                {
                    case "Mediator.CIF.BillPaymentWithSepahCard.Start":
                        cardNumber = "arg2";
                        break;
                    case "Mediator.CIF.TransferAccToCard.Start":
                        cardNumber = "arg4";
                        break;
                    case "Mediator.CIF.CheckDupplicateTransaction":
                        cardNumber = "arg5";
                        break;
                    default:
                        cardNumber = "arg4";
                        break;
                }

                var queryStrings = new Dictionary<string, string>()
                {
                   {"serviceName","getCardInformation"},
                   {"userName", dispatcherMessage.ApiOptions["CMSHttpUsername"]},
                   {"password",dispatcherMessage.ApiOptions["CMSHttpPassword"]},
                   { "cardPAN", xmlElement.GetXmlPropValue(cardNumber)}
                };

                dispatcherMessage.EndPointModel.QueryStrings = queryStrings;
                dispatcherMessage.EndPointModel.MethodName = "";
                dispatcherMessage.ContentType = "text/xml";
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
                dispatcherMessage.EndPointResponse = FillFailedResponse(message.EnMessage);
                dispatcherMessage.ContentType = "application/xml";
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseObject>();
                if (await response.CmsRscodeKeyGenerator() != "Success-General")
                {
                    dispatcherMessage.EndPointResponse = FillFailedResponse(response.Message);
                    dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                    dispatcherMessage.FlowState = false;
                }
                else
                    dispatcherMessage.SetExtraValue("AccountNumber", response.MainAccountNumber);
            }
            catch (Exception ex)
            {
                dispatcherMessage.FlowState = false;
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = FillFailedResponse(message.FaMessage);
                logger.MediatorOutFlowCatch(ex.Message, ex);
            }
        }

        private string FillFailedResponse(string message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
             <S:Header>
                <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
             </S:Header>
             <S:Body>
                <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                   <faultcode>ns0:Server</faultcode>
                   <faultstring>com.sepah.entities.model.GateException</faultstring>
                   <detail>
                      <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                         <description>{message}</description>
                         <errorCode>UNSUCCESSFUL</errorCode>
                      </ns0:GateException>
                   </detail>
                </ns0:Fault>
             </S:Body>
            </S:Envelope>";
        }
    }
}
