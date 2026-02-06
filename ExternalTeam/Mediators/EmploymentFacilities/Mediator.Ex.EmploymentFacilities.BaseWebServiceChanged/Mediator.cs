using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Mediator.Ex.EmploymentFacilities.BaseWebServiceChanged.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.EmploymentFacilities.BaseWebServiceChanged.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.EmploymentFacilities.BaseWebServiceChanged.Helpers;

//ESBEX-3033
namespace Mediator.Ex.EmploymentFacilities.BaseWebServiceChanged
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>(MediatorConst.Token);
                if (string.IsNullOrWhiteSpace(token))
                    throw new MediatorException("EmploymentFacilitiesTokenIsEmpty", (int)RsCodeType.UnknownError);

                CalculateHeaders(dispatcherMessage, token);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EmploymentFacilitiesResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("EmploymentFacilitiesResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                if (response.StatusCode is null)
                    throw new MediatorException("EmploymentFacilitiesResponseStatusCodeIsNull", (int)RsCodeType.InvalidServerResponse);

                if (response.Result is null)
                    throw new MediatorException("EmploymentFacilitiesResponseIsNotValid", (int)RsCodeType.InvalidServerResponse);

                if (response.Result.ErrorCode is null)
                    throw new MediatorException("EmploymentFacilitiesResponseErrorCodeIsNull", (int)RsCodeType.InvalidServerResponse);

                else if (response.Result.Data is null || !response.Result.Data.Any())
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);

                if (response.Result.ErrorCode == 0 && response.StatusCode == (int)ProviderRsCodeType.SuccessResult)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                else
                {
                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.Source, response.Result.ErrorCode.ToSafeString());

                    if (!string.IsNullOrWhiteSpace(response.Result.ErrorMessage))
                        message.FaMessage = response.Result.ErrorMessage;
                }


                result = Result.Create(message, response);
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

        #region Private Methods

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string token)
        {
            var headersKeyValues = new Dictionary<string, string>
            {
                { MediatorConst.Authorization,$"{MediatorConst.Bearer} {token}"}
            };

            HeaderHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        #endregion
    }
}