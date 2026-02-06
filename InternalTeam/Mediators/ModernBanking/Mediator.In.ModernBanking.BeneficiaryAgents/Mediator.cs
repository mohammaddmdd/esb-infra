using Mediator.In.ModernBanking.BeneficiaryAgents.Helpers;
using Mediator.In.ModernBanking.BeneficiaryAgents.Models;
using Mediator.In.ModernBanking.BeneficiaryAgents.Shared;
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
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.ModernBanking.BeneficiaryAgents
{
    public class Mediator : IMediator
    {

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Validator.AccessToken(dispatcherMessage);
                var inputRequestString = dispatcherMessage.BodyBytes.ConvertToString();
                if (!string.IsNullOrWhiteSpace(inputRequestString))
                {
                    var inputRequest = inputRequestString.JsonDeserialize<InputRequestModel>();
                    if (!string.IsNullOrEmpty(inputRequest.NationalCode))
                    {
                        if (dispatcherMessage.RequestHeaders.ContainsKey("NATIONAL_ID"))
                            dispatcherMessage.RequestHeaders.Remove("NATIONAL_ID");
                        dispatcherMessage.RequestHeaders.Add("NATIONAL_ID", new string[] { inputRequest.NationalCode });
                    }
                }
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhandeledInflowExc", ex);
                throw new MediatorException("UnhandeledInflowExc",(int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.AuthenticationError);
                    dispatcherMessage.EndPointResponse = ResultModel.SetFailed(message);

                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    dispatcherMessage.EndPointResponse = ResultModel.SetSuccess(response, message);
                }
                else
                {
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    dispatcherMessage.EndPointResponse = ResultModel.SetFailed(message);

                }
                dispatcherMessage.ContentType = Consts.contentType;
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhandeledOutFlowExc", ex);
                throw new MediatorException("UnhandeledOutFlowExc", (int)RsCodeType.UnknownError);

            }
        }


    }
}