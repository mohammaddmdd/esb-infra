using Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Models;
using Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HeaderHelper = Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Helpers.HeaderHelper;

namespace Mediator.Dgt.Pod.PodSpace.PodDownloadFile
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (string.IsNullOrWhiteSpace(inputRequest.Token))
                    inputRequest.Token = dispatcherMessage.ApiOptions["PodTinyLinkToken"];

                inputRequest.ValidateToken();

                var requestHeaders = new Dictionary<string, string>
                {
                    { "Authorization", $"Bearer {inputRequest.Token}"},
                    { "Accept-Language", dispatcherMessage.ApiOptions["Dgt-PodSpaceDownloadFile-AcceptLanguage"]}
                };
                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.EndPointModel.EndPointUri = $"{dispatcherMessage.GetEndPoint()}/{inputRequest.Hash}";
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.CreateRequest(inputRequest);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message = null;
                Response response = null;
                PodDownloadFileDto fileInfo = null;

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    fileInfo = GetFileInfo(dispatcherMessage);
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                }
                else
                {
                    response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                    message = await requestManager.GetThirdPartyResultMessages("DgtPodSpaceSource", response.Status.ToSafeString());

                    var duplicateCodes = dispatcherMessage.StaticValues["PodDownloadFileDuplicateCodes"].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                    if (duplicateCodes.Contains(response.Status.ToSafeString()))
                        message.FaMessage = response.Message.ToSafeString();

                    if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                        message.FaMessage = response.Message;
                }

                dispatcherMessage.EndPointResponse = Result.Create(message, fileInfo, response).ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        private PodDownloadFileDto GetFileInfo(DispatcherMessage dispatcherMessage)
        {
            PodDownloadFileDto dto = new PodDownloadFileDto();
            try
            {
                dto.File = dispatcherMessage.EndPointResponse;
                dispatcherMessage.ResponseHeaders.TryGetValue(dispatcherMessage.ApiOptions["Dgt-PodSpaceDownloadFile-ContentDisposition"], out var contentDisposition);
                dto.FileName = contentDisposition?[0].ToSafeString();
            }
            catch (Exception)
            {
                throw;
            }

            return dto;
        }

    }
}
