using Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Helpers;
using Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Models;
using Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

//ESBEX-2925
namespace Mediator.Ex.Sitaad.Tax.InquiryBankTransactions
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

                var packageIdValue = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PackageId);
                var Token = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.TokenValue);
                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiKeyValue);

                CalculateHeader(dispatcherMessage, Token, apiKey, packageIdValue);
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
                    throw new MediatorException("SitaadTaxResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<List<Response>>() ?? throw new MediatorException("SitaadTaxResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                if (response is null || !response.Any())
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);
                else
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var result = Result.Create(message,inputRequest.ReferenceNumber, response);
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

        private static void CalculateHeader(DispatcherMessage dispatcherMessage, string taxToken, string apiKey, string pid)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.PackageId, pid },
                { MediatorConst.Token, taxToken },
                { MediatorConst.ApiKey, apiKey },
                { MediatorConst.ClientAddress, dispatcherMessage.ClientIp },
                { MediatorConst.ContentType, MediatorConst.JsonContentType }
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        #endregion
    }
}