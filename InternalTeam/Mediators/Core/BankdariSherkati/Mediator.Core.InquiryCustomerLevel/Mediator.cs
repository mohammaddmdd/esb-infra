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

namespace Mediator.Core.InquiryCustomerLevel
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (!IsValidRequestModel(model))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1207);
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, message.FaMessage);
                    return;
                }

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                    {"fromDate",model.FromDate}
                };

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var requestTrackingCode = dispatcherMessage.ResponseHeaders.ContainsKey("CorporateBanking-RequestTrackingCode") ? dispatcherMessage.ResponseHeaders["CorporateBanking-RequestTrackingCode"].FirstOrDefault() : null;
                    if (dispatcherMessage.EndPointResponse == "[]")
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = SetSuccessResult(message, null, requestTrackingCode);
                    }
                    else
                    {
                        var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ResponseModel>>();
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = SetSuccessResult(message, responseModel, requestTrackingCode);
                    }
                }
                else
                {
                    if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1038);
                        dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, message.FaMessage);
                    }
                    else if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.InternalServerError)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1123);
                        dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, message.FaMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private bool IsValidRequestModel(RequestModel model)
        {
            try
            {
                var items = model.FromDate.Split('-');
                var date = items[0] + items[1] + items[2];
                return PersianDateTimeHelper.TryParse(date, out _);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private string SetSuccessResult(Message message, List<ResponseModel> dataList, string requestTrackingCode)
        {
            return new
            {
                IsSuccess = true,
                Message = message.FaMessage,
                message.RsCode,
                RequestTrackingCode = requestTrackingCode,
                ResultData = dataList?.Select(c => new
                {
                    CustomerNumber = c.CustomerNumber.ToString(),
                    CustomerLevel = c.CustomerLevel.ToString()
                })
                .ToList()
            }.ToJson();
        }

        private string SetUnsuccessResponse(int rsCode, string responseMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = responseMessage,
                RequestTrackingCode = (string)null
            }.ToJson();
        }
    }
}
