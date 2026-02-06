using Mediator.In.ModernBanking.PayInstallment.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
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

namespace Mediator.In.ModernBanking.PayInstallment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                CalculateHeaders(dispatcherMessage);
                dispatcherMessage.EndPointModel.EndPointUri += $"loans/{inputRequest.LoanNumber}/pay-installment";
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(inputRequest).ConvertToBytes();
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhandeledInflowExc", ex);
                throw new MediatorException("UnhandeledInflowExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

                if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1865);
                    response.message = string.Empty;
                    dispatcherMessage.EndPointResponse = ResultModel.SetFailed(response, message);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {

                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.SetSuccess(response, message); 
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    var message = await requestManager.GetThirdPartyResultMessages("ModernBanking", response.code); 
                    dispatcherMessage.EndPointResponse = ResultModel.SetFailed(response, message); 
                }
                else
                {
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.SetFailed(response, message);

                }

            }
            catch (MediatorException mex)
            {
                throw mex; 
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("UnhandeledOutFlowExc", ex);
                throw new MediatorException("UnhandeledOutFlowExc", 0);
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
            }

        }

    }
}