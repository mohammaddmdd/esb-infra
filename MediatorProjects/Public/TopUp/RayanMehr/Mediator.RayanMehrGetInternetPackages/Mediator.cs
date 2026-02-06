using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.RayanMehrGetInternetPackages
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var merchantId = mediatorOptions["RayanMehrTopupMerchantId"];
                var username = mediatorOptions["RayanMehrTopupUsername"];
                var password = mediatorOptions["RayanMehrTopupPassword"];

                string request = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:ray=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"">
                   <soapenv:Header>
                        <wsse:Security xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
                        <wsse:UsernameToken>
                            <wsse:Username>{username}</wsse:Username><wsse:Password>{password}</wsse:Password>
                        </wsse:UsernameToken>
                        </wsse:Security>
                   </soapenv:Header>
                   <soapenv:Body>
                      <tem:GetInternetPackages>
                         <!--Optional:-->
                         <tem:request>
                            <ray:MerchantId>{merchantId}</ray:MerchantId>
                         </tem:request>
                      </tem:GetInternetPackages>
                   </soapenv:Body>
                </soapenv:Envelope>";

                dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
                {
                    {"SOAPAction", new[] {"http://tempuri.org/IEchargeServiceV7/GetInternetPackages"}}
                };
                dispatcherMessage.SecondaryBodyBytes = request.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml";

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException(ex.Message, 0);
            }

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                Message message = await requestManager.GetResultMessageByRsCode(1);
                string result = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage,
                    ResultData = response.Body.GetInternetPackagesResponse.GetInternetPackagesResult.Boltons.BoltonV7
                }.ToJson();

                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
