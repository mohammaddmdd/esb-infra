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
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.RayanMehrGetStatusByUserTId
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();
                if (requestItem.UserTId.Length > 20)
                    throw new MediatorException("داده های ورودی اشتباه است", 1038);


                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var merchantId = mediatorOptions["RayanMehrTopupMerchantId"];
                var username = mediatorOptions["RayanMehrTopupUsername"];
                var password = mediatorOptions["RayanMehrTopupPassword"];

                dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
                {
                    {"SOAPAction", new[] {"http://tempuri.org/IEchargeServiceV7/GetStatusByOptionalMerchantData"}}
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
                                      <tem:GetStatusByOptionalMerchantData>
                                         <!--Optional:-->
                                         <tem:request>
                                            <ray:MerchantId>{merchantId}</ray:MerchantId>
                                            <ray:OptionalMerchantData>{requestItem.UserTId}</ray:OptionalMerchantData>
                                         </tem:request>
                                      </tem:GetStatusByOptionalMerchantData>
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
                Message message;
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();

                if ((response.Body.GetStatusByOptionalMerchantDataResponse.GetStatusByOptionalMerchantDataResult.StatusCode == "1" && response.Body.GetStatusByOptionalMerchantDataResponse.GetStatusByOptionalMerchantDataResult.ResultCode == "0") ||
                    !string.IsNullOrEmpty(response.Body.GetStatusByOptionalMerchantDataResponse.GetStatusByOptionalMerchantDataResult.TransactionId))
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = new
                        {
                            EChargeId = response.Body.GetStatusByOptionalMerchantDataResponse.GetStatusByOptionalMerchantDataResult.TransactionId.ToSafeLong(),
                            TransactionStatusCode = response.Body.GetStatusByOptionalMerchantDataResponse.GetStatusByOptionalMerchantDataResult.TransactionStatusCode.ToSafeInt(),
                            OperationTid = response.Body.GetStatusByOptionalMerchantDataResponse.GetStatusByOptionalMerchantDataResult.OperationTransactionId

                        }
                    }.ToJson();
                }
                else
                {
                    if (response.Body.GetStatusByOptionalMerchantDataResponse.GetStatusByOptionalMerchantDataResult.ResultCode != "0")
                        message = await requestManager.GetThirdPartyResultMessages("RayanMehr", response.Body.GetStatusByOptionalMerchantDataResponse.GetStatusByOptionalMerchantDataResult.ResultCode);
                    else
                        message = await requestManager.GetResultMessageByRsCode(0);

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
