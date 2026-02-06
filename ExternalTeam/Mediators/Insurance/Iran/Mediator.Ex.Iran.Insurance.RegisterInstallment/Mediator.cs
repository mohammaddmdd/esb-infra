using Mediator.Ex.Iran.Insurance.RegisterInstallment.Helpers;
using Mediator.Ex.Iran.Insurance.RegisterInstallment.Shared;
using Mediator.Ex.Iran.Insurance.RegisterInstallment.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

//ESBEX-2930
namespace Mediator.Ex.Iran.Insurance.RegisterInstallment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);
                CalculateHeader(dispatcherMessage, apiKey);

                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.InstallmentStatusInquiry}", inputRequest.ToSafeJson());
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
                    throw new MediatorException("InsuranceResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("InsuranceResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                if (response.IsSuccess.GetValueOrDefault())
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                else
                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName,response.RsCode.ToSafeString());

                var result = Result.Create(message, response);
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

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string apiKey)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.ApiKey, apiKey },
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        #endregion
    }
}