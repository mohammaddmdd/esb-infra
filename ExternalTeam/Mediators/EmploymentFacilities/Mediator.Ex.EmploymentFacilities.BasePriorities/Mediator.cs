using HeaderHelper = Mediator.Ex.EmploymentFacilities.BasePriorities.Helpers.HeaderHelper;
using Mediator.Ex.EmploymentFacilities.BasePriorities.Models;
using Mediator.Ex.EmploymentFacilities.BasePriorities.Shared;
using Mediator.Ex.EmploymentFacilities.Periorities.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;
using ServiceBus.ApiGateway.Core.Business.Enums;

//ESBEX-2870
namespace Mediator.Ex.EmploymentFacilities.BasePriorities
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EmploymentFacilitiesResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response is null)
                    throw new MediatorException("EmploymentFacilitiesResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;
                Message message;

                if (response.StatusCode is null || response.StatusCode != (int)ProviderRsCodeType.SuccessResult)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    result = Result.Create(message);
                }
                else
                {
                    if (response.Result.ErrorCode != null && response.Result.ErrorCode != (int)ProviderRsCodeType.SuccessResult)
                    {
                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.Source, response.Result.ErrorCode.ToSafeString());
                        result = Result.Create(message);
                    }
                    else if (response.Result?.Data is null || !response.Result.Data.Any())
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                        result = Result.Create(message);
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        result = Result.Create(message, response);
                    }
                }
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


        #region PrivateMethods

        public static void CalculateHeaders(DispatcherMessage dispatcherMessage, string token)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.Authorization,$"{MediatorConst.Bearer} {token}"},
            };
            HeaderHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        #endregion
    }
}