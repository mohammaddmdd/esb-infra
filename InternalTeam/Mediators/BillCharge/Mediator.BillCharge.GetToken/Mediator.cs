using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.BillCharge.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(2);
                dispatcherMessage.EndPointModel.MethodName = "";

                var key = "BillChargeToken:" + mediatorOptions["BillChargeUsername"];
                var token = await cacheService.GetKey<string>(key);

                if (string.IsNullOrWhiteSpace(token))
                {
                    await cacheService.GetLock("BillChargeLock");

                    token = await cacheService.GetKey<string>(key);
                    if (!string.IsNullOrWhiteSpace(token))
                        await cacheService.ReleaseLock("BillChargeLock");
                    else
                    {
                        var billChargeUserName = mediatorOptions["BillChargeUsername"];
                        var billChargePassword = mediatorOptions["BillChargePassword"];

                        var querystrings = new Dictionary<string, string>
                        {
                            {"username",billChargeUserName},
                            {"password",billChargePassword}
                        };

                        dispatcherMessage.EndPointModel.QueryStrings = querystrings;
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                        dispatcherMessage.ContentType = "text/plain";
                        return;
                    }
                }

                dispatcherMessage.SetExtraValue("BillChargeToken", token);
                dispatcherMessage.IsPreMediationStep = true;

            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("BillCharge.GetToken failed.", ex);
                await cacheService.ReleaseLock("BillChargeLock");
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            ResponseModel response = null;
            try
            {
                response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                logger.MediatorOutFlowData(response.Error);
            }
            catch (Exception)
            {
            }

            if (dispatcherMessage.IsSuccessStatusCode && response == null)
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var key = "BillChargeToken:" + mediatorOptions["BillChargeUsername"];

                int.TryParse(mediatorOptions["BillChargeExpireTime"], out var billChargeExpireTime);

                var token = new BillChargeToken
                {
                    JWTToken = "Bearer " + dispatcherMessage.EndPointResponse,
                    ExpiresIn = billChargeExpireTime - 600
                };
                var tokenExpiresIn = TimeSpan.FromSeconds(token.ExpiresIn);

                await cacheService.SetAsync(key, token.JWTToken, tokenExpiresIn);
                dispatcherMessage.SetExtraValue("BillChargeToken", token.JWTToken);

                await cacheService.ReleaseLock("BillChargeLock");
            }
            else
            {
                await cacheService.ReleaseLock("BillChargeLock");

                if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper())
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = GetCIFBadResponse(message.FaMessage);
                    dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                    dispatcherMessage.FlowState = false;
                }
                else
                {
                    if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.RequestTimeout)
                        throw new MediatorException("Get BillCharge Token TimeOut.", 804);
                    else
                        throw new MediatorException("Get BillCharge Token Failed.", 0);
                }
            }
        }
        private string GetCIFBadResponse(string message)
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

    public class ResponseModel
    {
        public string Guid { get; set; }
        public string RsCode { get; set; }
        public string Error { get; set; }
    }
}
