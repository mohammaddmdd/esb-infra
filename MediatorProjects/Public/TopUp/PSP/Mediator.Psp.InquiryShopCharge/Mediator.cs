using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Mediator.Psp.InquiryShopCharge
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
               
                var shopToken = dispatcherMessage.GetExtraValue<string>("ShopServiceToken");
                if (string.IsNullOrEmpty(shopToken))
                {
                    await cacheService.DeleteKey("ShopToken");
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Psp.ShopGetToken");
                    return;
                }

                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { shopToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new string[] { shopToken };
                
                var result = new
                {
                    invoiceId = request.InvoiceId,
                    operatorId = request.OperatorId,
                    transactionDate = request.TransactionDate
                }.ToJson();

                dispatcherMessage.SecondaryBodyBytes = result.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                logger.MediatorInFlowCatch("MediatorInflowExc", ex);
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await cacheService.DeleteKey("ShopToken");
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Psp.ShopGetToken");
                    return;
                }
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    throw new MediatorException("UnsuccessfulStatusCode", 1197);
                }

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();
                var message = await requestManager.GetThirdPartyResultMessages("SHOP", response.ResultCode);
                var pattern = new Regex($@"{ mediatorOptions["ShopUsername"] }[_\-\/]*");
                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        message.RsCode,
                        IsSuccess = true,
                        Message = message.FaMessage,
                        ResultData = new
                        {
                            InvoiceId = pattern.Replace(response.InvoiceId, string.Empty),
                            response.OperatorResponseCode,
                            response.OperatorResponseMsg
                        }

                    }.ToJson();
                }
                else
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        message.RsCode,
                        IsSuccess = false,
                        Message = message.RsCode == 0 ? response.ResultMsg : message.FaMessage,
                        ResultData = new
                        {
                            InvoiceId = pattern.Replace(response.InvoiceId, string.Empty),
                            response.OperatorResponseCode,
                            response.OperatorResponseMsg
                        }
                    }.ToJson();
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                logger.MediatorOutFlowCatch("MediatorOutflowExc", ex);
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }       
    }
}
