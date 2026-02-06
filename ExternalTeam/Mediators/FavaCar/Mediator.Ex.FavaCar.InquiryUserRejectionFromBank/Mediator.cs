using System;
using System.Linq;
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
using Mediator.Ex.FavaCar.InquiryUserRejectionFromBank.Models;
using Mediator.Ex.FavaCar.InquiryUserRejectionFromBank.Shares;
using Mediator.Ex.FavaCar.InquiryUserRejectionFromBank.Helpers;

namespace Mediator.Ex.FavaCar.InquiryUserRejectionFromBank
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                var favaCarToken = dispatcherMessage.GetExtraValue<string>(MediatorConst.Token);

                CalculateHeaders(dispatcherMessage, favaCarToken);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.ContentType = MediatorConst.TextPlainContentType;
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
                    throw new MediatorException("FavaCarResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("FavaCarResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var rsCode = (int)(response.Success.ToSafeBool()
                    ? response.Result == null ? RsCodeType.RecordNotFoundGeneral : RsCodeType.SuccessResult
                    : RsCodeType.InvalidServerResponse);

                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                Result result;
                if (response.Success.ToSafeBool())
                    result = Result.CreateSuccess(message, response);
                else
                {
                    if (response.Error != null && !string.IsNullOrWhiteSpace(response.Error.Message))
                        message.FaMessage = response.Error.Message;

                    result = Result.CreateUnsuccess(message);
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
