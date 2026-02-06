using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MBSModels;

namespace Mediator.Bi.GetCustomerLevelCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                    {"CustomerId", requestItem.CustomerNumber.ToString()  },
                    {"ServiceCode", requestItem.ServiceCode  }
                };
                dispatcherMessage.HttpMethod = HttpMethodType.Get;

            }
            catch (MediatorException)
            {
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
                string endpointResponse;
                string CustomerLevelCode = "";
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    endpointResponse = SetUnsuccessResult(message.FaMessage,message.RsCode);
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                }
                else
                {
                    if (dispatcherMessage.EndPointResponse != "null" && !string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                        CustomerLevelCode = dispatcherMessage.EndPointResponse.JsonDeserialize<string>();
                    Message message;
                    message = await requestManager.GetResultMessageByRsCode(1);
                   endpointResponse= SetSuccessResult(message, CustomerLevelCode);
                }


                dispatcherMessage.EndPointResponse = endpointResponse;

                    dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private string SetSuccessResult(Message message, string CustomerLevelCode)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ResultData =  new
                {
                  CustomerLevelCode 
                } 
            }.ToJson();
        }

        private static string SetUnsuccessResult(string errorMessage, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                Message = errorMessage,
                RsCode = rsCode
            }.ToJson();
        }


    }
}
