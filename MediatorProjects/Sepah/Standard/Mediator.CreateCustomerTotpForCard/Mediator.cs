using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Xml.Linq;
using System.IO;

namespace Mediator.CreateCustomerTotpForCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager,IBackendCacheService cacheService)
        {
            var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            string sepahUsername = mediatorOptions["SepahUsername"];
            string sepahPassword = mediatorOptions["SepahPassword"];
            string gateIndex = mediatorOptions["SepahGateIndex"];
            string gateType = mediatorOptions["SepahGateType"];

            string requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestItem = requestContents.JsonDeserialize<RequestObject>();

            try
            {
                if (string.IsNullOrWhiteSpace(requestItem.NationalCode) || (requestItem.NationalCode != null && requestItem.NationalCode.StartsWith("0")))
                    throw new MediatorException("Invalid data", 1676);

                if (string.IsNullOrWhiteSpace(requestItem.MobileNumber) || (requestItem.MobileNumber != null && !requestItem.MobileNumber.StartsWith("98")))
                    throw new MediatorException("Invalid data", 1674);

                if (string.IsNullOrWhiteSpace(requestItem.CardNumber))
                    throw new MediatorException("Invalid data", 1675);


                var sendingXml = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ws=""http://ws/"">
                               <soapenv:Header/>
                               <soapenv:Body>
                                  <ws:createCustomerTotpForCard>
                                   <clientInfo>
                                        <gateIndex>{gateIndex}</gateIndex>
                                        <gateType>{gateType}</gateType>
                                        <sequence>{(await cacheService.GetSequenceNumber()).ToString().PadLeft(8, '0')}</sequence>
                                        <userCredentials>
                                           <userName>{sepahUsername}</userName>
                                           <userPassword>{sepahPassword}</userPassword>
                                        </userCredentials>
                                        </clientInfo>
                                     <nationalCode>{requestItem.NationalCode}</nationalCode>
                                     <mobileNumber>{requestItem.MobileNumber}</mobileNumber>
                                     <cardNumber>{requestItem.CardNumber}</cardNumber>
                                     <confirmType>USSD_TOTP</confirmType>
                                  </ws:createCustomerTotpForCard>
                               </soapenv:Body>
                            </soapenv:Envelope>";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                dispatcherMessage.EndPointModel.MethodName = "";
            }
            catch (MediatorException mex)
            {
                logger.MediatorInFlowCatch("Mediator.CreateCustomerTotpForCard failed.", mex);
                var message = await requestManager.GetResultMessageByRsCode(mex.RsCode);
                dispatcherMessage.EndPointResponse = ReturnResult(message);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Mediator.CreateCustomerTotpForCard failed.", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = ReturnResult(message);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(Encoding.UTF8.GetBytes(dispatcherMessage.EndPointResponse)));
            var errorCode = xmlElement.GetXmlPropValue("errorCode");

            Message message;
            if (errorCode == "SUCCESSFUL" || errorCode == "SERVICE_DUPLICATION_CARD_ACTIVATION")
                message = await requestManager.GetResultMessageByRsCode(1);
            else
                message = await requestManager.GetThirdPartyResultMessages("Sepah", errorCode);
            var resultMessage = ReturnResult(message);

            dispatcherMessage.EndPointResponse = resultMessage;
            dispatcherMessage.ContentType = "text/xml";
        }

        private string ReturnResult(Message message)
        {
            return new
            {
                IsSuccess = message.RsCode == 1,
                message.RsCode,
                Message = message.FaMessage,
            }.ToJson();
        }
    }
}
