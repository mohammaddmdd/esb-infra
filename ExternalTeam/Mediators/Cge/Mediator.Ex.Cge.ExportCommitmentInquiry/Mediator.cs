using System.Net;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Cge.ExportCommitmentInquiry.Models;
using Mediator.Ex.Cge.ExportCommitmentInquiry.Shared;
using Mediator.Ex.Cge.ExportCommitmentInquiry.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-3671
namespace Mediator.Ex.Cge.ExportCommitmentInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var uriFormat = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UriFormat);
                dispatcherMessage.EndPointModel.EndPointUri =
                string.Format(uriFormat, dispatcherMessage.GetEndPoint(), inputRequest.NationalId);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
                CalculateHeaders(dispatcherMessage, username, password);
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
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                Result result;

                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    logger.LogInformation($"HttpStatusCode Is : {(int)dispatcherMessage.StatusCode}");


                    if ((int)dispatcherMessage.StatusCode == (int)HttpStatusCode.NotFound)
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NotFoundNationalId);
                        if(response.Detail != null && !string.IsNullOrWhiteSpace(response.Detail))
                          message.FaMessage = response.Detail;
                        result = Result.Create(message);
                    }
                    else if ((int)dispatcherMessage.StatusCode == (int)HttpStatusCode.Forbidden)
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.IncorrectAuthenticationInformation);
                        if (response.Detail != null && !string.IsNullOrWhiteSpace(response.Detail))
                            message.FaMessage = response.Detail;
                        result = Result.Create(message);
                    }
                    else if(response.Detail != null && !string.IsNullOrWhiteSpace(response.Detail))
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                        if (response.Detail != null && !string.IsNullOrWhiteSpace(response.Detail))
                            message.FaMessage = response.Detail;
                        result = Result.Create(message);
                    }
                    else
                        result = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse));

                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Create(message, response);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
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

        #region PrivateMethod
        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string username, string password)
        {
            var auth = $"{username}:{password}";
            string authBasic = $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";

            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.Authorization, authBasic},
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }
        #endregion

    }
}
