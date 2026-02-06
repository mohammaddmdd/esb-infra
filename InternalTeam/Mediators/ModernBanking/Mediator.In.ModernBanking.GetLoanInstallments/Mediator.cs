using Mediator.In.ModernBanking.GetLoanInstallments.Models;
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
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.ModernBanking.GetLoanInstallments
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                CalculateHeaders(dispatcherMessage); 
                dispatcherMessage.EndPointModel.EndPointUri += $"loans/{inputRequest.LoanNumber}/installments";
                if (inputRequest.PageNumber != null)
                {
                    dispatcherMessage.EndPointModel.QueryStrings.Add("input.pageNumber", $"{inputRequest.PageNumber}");
                }
                if (!string.IsNullOrEmpty(inputRequest.RespiteSerial))
                {
                    dispatcherMessage.EndPointModel.QueryStrings.Add("input.respiteSerial", $"{inputRequest.RespiteSerial}");
                }


                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/html";

            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("unhandeledExc", ex);
                throw new MediatorException("unhandeledExc", 0);
            }
        }

        private void CalculateHeaders(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue("AccessToken", out var token))
            {
                throw new MediatorException("AccessToken Header not Set", 1038,
                    new List<ErrorItem> {
                            new ErrorItem {
                                Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header"
                            } });
            }
            else
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                {
                    dispatcherMessage.RequestHeaders.Remove("Authorization");
                    dispatcherMessage.RequestHeaders.Add("Authorization ", token);
                }
                else
                {
                    dispatcherMessage.RequestHeaders.Add("Authorization ", token);
                }
                //dispatcherMessage.RequestHeaders.Remove("AccessToken");
            }

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1865);
                    dispatcherMessage.EndPointResponse = ResultModel.SetFailed(message, null);

                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModelFailed>();
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.SetFailed(message, response.message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;

                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModelSuccess>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.SetSuccess(response, message);

                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.SetFailed(message, null);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;

                }

            }
            catch (Exception ex)
            {

                logger.MediatorOutFlowCatch("unhandeledExc", ex);
                throw new MediatorException("UnhandeledOutflowExc", 0); 
            }
        }
    }
}
