using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.RayanMehrIsProductAvailable
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();

                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var merchantId = mediatorOptions["RayanMehrTopupMerchantId"];
                var username = mediatorOptions["RayanMehrTopupUsername"];
                var password = mediatorOptions["RayanMehrTopupPassword"];

                dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
                {
                    {"SOAPAction", new[] {"http://tempuri.org/IEchargeServiceV7/IsProductAvailable"}}
                };

                string request = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:ray=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"">
                               <soapenv:Header>
                                      <wsse:Security xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
                                        <wsse:UsernameToken>
                                        <wsse:Username>{username}</wsse:Username><wsse:Password>{password}</wsse:Password>
                                      </wsse:UsernameToken>
                                     </wsse:Security>
                                  </soapenv:Header>
                               <soapenv:Body>
                                  <tem:IsProductAvailable>
                                     <!--Optional:-->
                                     <tem:request>
                                        <ray:MerchantId>{merchantId}</ray:MerchantId>
                                        <ray:ProductId>{requestItem.ProductId}</ray:ProductId>
                                     </tem:request>
                                  </tem:IsProductAvailable>
                               </soapenv:Body>
                            </soapenv:Envelope>";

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

                if (response.Body.IsProductAvailableResponse.IsProductAvailableResult.StatusCode == "1" && response.Body.IsProductAvailableResponse.IsProductAvailableResult.ResultCode == "0")
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = new
                        {
                            response.Body.IsProductAvailableResponse.IsProductAvailableResult.IsAvailable
                        }
                    }.ToJson();
                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessages("RayanMehr", response.Body.IsProductAvailableResponse.IsProductAvailableResult.ResultCode);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage,
                    }.ToJson();

                }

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
