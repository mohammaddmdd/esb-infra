using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Mediator.In.Bi.IssuedChequeReport.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Bi.IssuedChequeReport
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.EndPointModel.EndPointUri += dispatcherMessage.ApiOptions["IssuedChequeReportKey"];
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
                {"commitedDepositNumber_v", requestModel.CommitedDepositNumber}
            };
            if (!string.IsNullOrEmpty(requestModel.ChequeAmountFrom)) 
                queryStringRequest.Add("chequeAmountFrom_v", requestModel.ChequeAmountFrom);
            if (!string.IsNullOrEmpty(requestModel.ChequeAmountTo)) 
                queryStringRequest.Add("chequeAmountTo_v", requestModel.ChequeAmountTo);
            if (!string.IsNullOrEmpty(requestModel.ChequeSeri)) 
                queryStringRequest.Add("chequeSeri_v",requestModel.ChequeSeri);
            if (!string.IsNullOrEmpty(requestModel.ChequeSerialFrom)) 
                queryStringRequest.Add("chequeSerialFrom_v",requestModel.ChequeSerialFrom);
            if (!string.IsNullOrEmpty(requestModel.ChequeSerialTo)) 
                queryStringRequest.Add("chequeSerialTo_v", requestModel.ChequeSerialTo);
            if (!string.IsNullOrEmpty(requestModel.SayadSerialNumber)) 
                queryStringRequest.Add("sayadSerialNumber_v", requestModel.SayadSerialNumber);
            if (!string.IsNullOrEmpty(requestModel.ChequeStateId)) 
                queryStringRequest.Add("chequeStateId_v", requestModel.ChequeStateId);
            if (!string.IsNullOrEmpty(requestModel.ChequeDateFrom)) 
                queryStringRequest.Add("chequeDateFrom_v",requestModel.ChequeDateFrom);
            if (!string.IsNullOrEmpty(requestModel.ChequeDateTo)) 
                queryStringRequest.Add("chequeDateTo_v",requestModel.ChequeDateTo);
            if (!string.IsNullOrEmpty(requestModel.ChequeDepositDateFrom)) 
                queryStringRequest.Add("chequeDepositDateFrom_v",requestModel.ChequeDepositDateFrom);
            if (!string.IsNullOrEmpty(requestModel.ChequeDepositDateTo)) 
                queryStringRequest.Add("chequeDepositDateTo_v",requestModel.ChequeDepositDateTo);
            return queryStringRequest;
        }
        #endregion
    }
}