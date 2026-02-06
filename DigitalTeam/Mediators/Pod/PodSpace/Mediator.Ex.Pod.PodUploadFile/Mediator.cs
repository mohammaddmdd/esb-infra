using Mediator.Ex.Pod.PodUploadFile.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Pod.PodUploadFile.Helpers.HeaderHelper;
using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;

namespace Mediator.Ex.Pod.PodUploadFile
{
    /// <summary>
    /// ESBDGT-621
    /// آپلود فایل
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (string.IsNullOrWhiteSpace(inputRequest.Token))
                    inputRequest.Token = dispatcherMessage.ApiOptions["PodTinyLinkToken"];

                inputRequest.Validate();
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);

                HeaderHelper.Add(dispatcherMessage, "Authorization", $"Bearer {inputRequest.Token}");
                dispatcherMessage.MultipartContents = new Dictionary<string, MultipartContent>
                {
                    { "file",  new MultipartContent()
                               {
                                   Content = Convert.FromBase64String(inputRequest.File),
                                   PropType = MultipartPropType.File,
                                   FileName = inputRequest.FileName
                               }
                    }
                };

                dispatcherMessage.ContentType = "multipart/form-data";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("ResponseNull", 0);

                dispatcherMessage.EndPointResponse = response.Status == 200
                     ? Result.CreateSuccess(await requestManager.GetResultMessageByRsCode(1), response).ToJson()
                     : Result.CreateFailed(await requestManager.GetThirdPartyResultMessages("PodTilin", response.Error), response).ToJson();

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
