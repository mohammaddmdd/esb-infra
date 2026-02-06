using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Mediator.In.Bi.InquiryArmedForcesPlansScore.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Bi.InquiryArmedForcesPlansScore
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.EndPointModel.EndPointUri += dispatcherMessage.ApiOptions["InquiryArmedForcesPlansScoreReportKey"];
                dispatcherMessage.EndPointModel.QueryStrings = GenerateQueryStringRequest(requestModel);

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
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    if (responseModel.Report.Any())
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel.Report);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                    }
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region Private Methods
        private Dictionary<string, string> GenerateQueryStringRequest(RequestModel requestModel)
        {
            var queryStringRequest = new Dictionary<string, string>
            {
                {"V_PLAN_CODE", requestModel.PlanCode},
                {"V_CUSTOMER_NUMBER", requestModel.CustomerNumber},
                {"V_DEPOSIT_NUMBER", requestModel.DepositNumber}
            };
            if (!string.IsNullOrEmpty(requestModel.FromDate))
                queryStringRequest.Add("V_FROM_DATE", requestModel.FromDate);
            if (!string.IsNullOrEmpty(requestModel.ToDate))
                queryStringRequest.Add("V_TO_DATE", requestModel.ToDate);
            if (!string.IsNullOrEmpty(requestModel.PercentScore.ToString()))
                queryStringRequest.Add("V_PERCENT", requestModel.PercentScore.ToString());

            return queryStringRequest;
        }
        #endregion
    }
}