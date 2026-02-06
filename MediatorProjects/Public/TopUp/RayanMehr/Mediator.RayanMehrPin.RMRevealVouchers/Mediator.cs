using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.RayanMehrPin.RMRevealVouchers
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (!dispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"))
                    dispatcherMessage.RequestHeaders.Add("SOAPAction", new[] { "http://tempuri.org/IEchargeServiceV7/RevealVouchers" });
                else
                    dispatcherMessage.RequestHeaders["SOAPAction"] = new[] { "http://tempuri.org/IEchargeServiceV7/RevealVouchers" };

                dispatcherMessage.SecondaryBodyBytes = requestModel.GenerateXmlRequest().ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                var resBody = response?.Body?.RevealVouchersResponse?.RevealVouchersResult;

                if (resBody == null)
                    throw new Exception("RevealVouchersResult null");

                var publicKey = dispatcherMessage.Client.CryptographyResponsePublicKey;
                var message = await requestManager.GetThirdPartyResultMessages("RayanMehr", resBody.ResultCode.ToString());
                if (resBody.StatusCode == 1 && resBody.ResultCode == 0)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ErrorList = (object)null,
                        ResultData = new
                        {
                            EChargeId = resBody.TransactionId,
                            Vouchers = resBody.Vouchers.Voucher
                            .Select(v => new
                            {
                                Serial=Common.Encrypt(v.Serial, publicKey, logger),
                                Pin = Common.Encrypt(v.Pin, publicKey, logger)
                            }).ToList()
                        }
                    }.ToJson();
                }
                else if (resBody.ResultCode == 0)
                {
                    message = await requestManager.GetResultMessageByRsCode(1978);
                    SetFailedResponse(dispatcherMessage, message);
                }
                else
                    SetFailedResponse(dispatcherMessage, message);
                
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private void SetFailedResponse(DispatcherMessage dispatcherMessage, Message message)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage,
                ErrorList = (object)null,
                ResultData = (object)null
            }.ToJson();
        }

        #endregion
    }
}
