using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.RayanMehrGetStatusByRefId
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            var options = await requestManager.GetMediatorServiceOptions();
            var username = options["RayanMehrTopupUsername"];
            var password = options["RayanMehrTopupPassword"];
            var merchantId = options["RayanMehrTopupMerchantId"];

            if (dispatcherMessage.RequestHeaders.ContainsKey("SOAPaction"))
                dispatcherMessage.RequestHeaders.Add("SOAPaction", new[] { "http://tempuri.org/IEchargeServiceV7/GetStatus" });
            else
                dispatcherMessage.RequestHeaders = new Dictionary<string, string[]> { { "SOAPaction", new[] { "http://tempuri.org/IEchargeServiceV7/GetStatus" } } };

            dispatcherMessage.SecondaryBodyBytes = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:ray=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"">
                        <soapenv:Header>
                        <wsse:Security xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
                        <wsse:UsernameToken>
                            <wsse:Username>{username}</wsse:Username><wsse:Password>{password}</wsse:Password>
                            </wsse:UsernameToken></wsse:Security>
                        </soapenv:Header>
                               <soapenv:Body>
                                  <tem:GetStatus>
                                     <!--Optional:-->
                                     <tem:request>
                                        <ray:MerchantId>{merchantId}</ray:MerchantId>
                                        <ray:ReferenceId>{requestItem.ReferenceId}</ray:ReferenceId>
                                     </tem:request>
                                  </tem:GetStatus>
                               </soapenv:Body>
                            </soapenv:Envelope>".ConvertToBytes();

            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "text/xml";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (response.Body.GetStatusResponse.GetStatusResult.StatusCode == "1" && response.Body.GetStatusResponse.GetStatusResult.ResultCode == "0")
                {
                    message = await requestManager.GetResultMessageByRsCode(1);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = new
                        {
                            EChargeId = requestItem.ReferenceId,
                            TransactionStatusCode = response.Body.GetStatusResponse.GetStatusResult.StatusCode,
                            OprationTid = response.Body.GetStatusResponse.GetStatusResult.OperationTransactionId
                        }

                    }.ToJson();
                }
                else
                {
                    if (response.Body.GetStatusResponse.GetStatusResult.ResultCode != "0")
                        message = await requestManager.GetThirdPartyResultMessages("RayanMehr", response.Body.GetStatusResponse.GetStatusResult.ResultCode);
                    else
                        message = await requestManager.GetResultMessageByRsCode(0);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                }

            }
            catch (Exception ex)
            {

                logger.MediatorOutFlowCatch("OutflowExc", ex);
                throw new MediatorException("OutflowExc", 0);
            }

        }
    }
}
