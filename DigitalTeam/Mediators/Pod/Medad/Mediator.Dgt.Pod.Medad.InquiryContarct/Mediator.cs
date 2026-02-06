using Mediator.Dgt.Pod.Medad.InquiryContract.Helpers;
using Mediator.Dgt.Pod.Medad.InquiryContract.Models;
using Mediator.Dgt.Pod.Medad.InquiryContract.Shared;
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
using System.Web;

namespace Mediator.Dgt.Pod.Medad.InquiryContract
{
    /// <summary>
    /// ESBDGT-352
    /// استعلام قرارداد
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var header = new Dictionary<string, string>
                {
                    { ConstVariables.Authorization , $"Bearer {dispatcherMessage.ApiOptions[Settings.MedadToken]}"},
                };
                HeadersHelper.AddHeaders(dispatcherMessage, header);

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, logger);
                dispatcherMessage.EndPointModel.EndPointUri = HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri).Replace("{CustomId}", inputRequest.CustomId.ToSafeString());
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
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
                string file = string.Empty;

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    file = dispatcherMessage.EndPointResponse;
                }
                else
                {
                    response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                    if (response == null)
                        throw new MediatorException("InquiryContractResponseIsNull", (int)RsCodeTypes.UnknownError);

                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.PodMedadSource, ((int)dispatcherMessage.StatusCode).ToSafeString());
                    var medadMessages = response.Message?.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();

                    if ((medadMessages?.Any()).GetValueOrDefault(false))
                        message.FaMessage = medadMessages.CreateErrorMessage();
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.NoMessageReceived);
                }

                dispatcherMessage.EndPointResponse = Result.Create(message, file).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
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
    }
}
