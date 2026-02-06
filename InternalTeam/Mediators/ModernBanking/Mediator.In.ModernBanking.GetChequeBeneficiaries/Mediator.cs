using Mediator.In.ModernBanking.GetChequeBeneficiaries.Helpers;
using Mediator.In.ModernBanking.GetChequeBeneficiaries.Models;
using Mediator.In.ModernBanking.GetChequeBeneficiaries.Shared;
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

namespace Mediator.In.ModernBanking.GetChequeBeneficiaries
{
    public class Mediator : IMediator
    {

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestString = dispatcherMessage.BodyBytes.ConvertToString();
                if (!string.IsNullOrEmpty(inputRequestString) && !string.IsNullOrWhiteSpace(inputRequestString))
                {
                    var inputRequest = inputRequestString.JsonDeserialize<InputRequestModel>();
                    if (!string.IsNullOrEmpty(inputRequest.NationalCode))
                    {
                        if (dispatcherMessage.RequestHeaders.ContainsKey("NATIONAL_ID"))
                            dispatcherMessage.RequestHeaders.Remove("NATIONAL_ID");
                        dispatcherMessage.RequestHeaders.Add("NATIONAL_ID", new string[] { inputRequest.NationalCode });
                    }
                }
                Validator.AccessToken(dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
                if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1865);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);

                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, response);
                }
                else
                {
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);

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
                throw new MediatorException("UnhandeledOutFlowExc", 0);

            }
        }

    }
}