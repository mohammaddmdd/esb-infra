using Mediator.In.Core.LoyalScoreHistory.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.Core.LoyalScoreHistory
{
    public class Mediator : IMediator
    {


        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                dispatcherMessage.EndPointModel.QueryStrings = GetQueryString(requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    if (responseModel != null && responseModel.StatusCode == 200)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                }
                else  
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
                

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }



        #region Private Methods
        private Dictionary<string,string> GetQueryString(RequestModel requestModel)
        {
          return  new Dictionary<string, string>
                {
                    {"customerNumber", requestModel.CustomerNumber  },
                    {"from", requestModel.FromDate.ToGregorianDateTimeStringWithFormat("yyyy/mm/dd","yyyy-MM-dd")},
                    {"to", requestModel.ToDate.ToGregorianDateTimeStringWithFormat("yyyy/mm/dd","yyyy-MM-dd")},
                    {"page", requestModel.Page},
                    {"size", requestModel.Size},
                };
        }
      
        
        #endregion
    }
}
