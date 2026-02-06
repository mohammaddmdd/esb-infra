using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Samtak.GetShomarehAbzarPardakht.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Samtak.GetShomarehAbzarPardakht.Shared;

namespace Mediator.Ex.Samtak.GetShomarehAbzarPardakht
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var username = dispatcherMessage.ApiOptions[SamtakConst.UserName];
                var password = dispatcherMessage.ApiOptions[SamtakConst.Password];

                var outputRequest = OutputRequest.Create(username, password);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = SamtakConst.JsonContentType;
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
                Message message;

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SamtakResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("SamtakResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var rsCode = response.ErrorList == null ? (int)RsCodeType.SuccessResult : (int)RsCodeType.InvalidServerResponse;
                message = await requestManager.GetResultMessageByRsCode(rsCode);

                List<ErrorItem> errors = null;
                if (dispatcherMessage.IsSuccessStatusCode && message.RsCode == (int)RsCodeType.SuccessResult && string.IsNullOrWhiteSpace(response.ReturnContent))
                        throw new MediatorException("ReturnContentIsNull", (int)RsCodeType.TheRequestedInformationNotFound);                
                else
                    errors = CreateErrorList(response);

                var result = Result.Create(message, response, errors);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = SamtakConst.JsonContentType;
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
        private List<ErrorItem> CreateErrorList(Response response)
        {
            if (response?.ErrorList == null || !response.ErrorList.Any())
                return null;
            var errorList = response.ErrorList
                .Select(e =>
                new ErrorItem
                {
                    Desc = e.Dsc,
                    Code = e.Code.ToSafeInt()
                })?.ToList();
            return errorList;
        }
        #endregion
    }
}
