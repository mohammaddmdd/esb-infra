using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.FavaCar.Domestic.RejectAdvocacyUser.V1.Shared;
using Mediator.Ex.FavaCar.Domestic.RejectAdvocacyUser.V1.Models;
using Mediator.Ex.FavaCar.Domestic.RejectAdvocacyUser.V1.Helpers;

namespace Mediator.Ex.FavaCar.Domestic.RejectAdvocacyUser.V1
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var favaCarToken = dispatcherMessage.GetExtraValue<string>(MediatorConst.TokenName);
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();                

                var bankName = dispatcherMessage.ApiOptions[MediatorConst.BankName];
                var outputRequest =  OutputRequest.Create(inputRequest, bankName);
                var outputRequestList = new List<OutputRequest>
                {
                    outputRequest
                };

                CalculateHeaders(dispatcherMessage, favaCarToken);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequestList.ToSafeJson().ConvertToBytes();
            }
            catch (MediatorException)
            {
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("FavaCarResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("FavaCarResponseIsNull", (int)RsCodeType.InvalidServerResponse);
                
                var rsCode = (int)(response.Success.ToSafeBool() && response.Result.ToSafeBool() ?  RsCodeType.SuccessResult : RsCodeType.InvalidServerResponse);
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                Result result;

                if (rsCode == (int)RsCodeType.SuccessResult)
                    result = Result.CreateSuccess(message, response);
                else
                    result = Result.CreateUnsuccess(message);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS       

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string favaCarToken)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.Authorization, favaCarToken },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }        

        #endregion
    }
}