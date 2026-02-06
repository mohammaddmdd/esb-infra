using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Afra.GetLastConscriptStatusV3.Start.Models;
using Mediator.Afra.GetLastConscriptStatusV3.Start.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

//ESBEX-3798
namespace Mediator.Afra.GetLastConscriptStatusV3.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                if (inputRequest.BirthDate != null && !string.IsNullOrWhiteSpace(inputRequest.BirthDate))
                {
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.MediatorIndex = 1;
                }
                else
                {
                    var outputRequest = OutputRequest.Create(inputRequest);
                    dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                    logger.LogInformation("Send NationalCode to get BirthDate");
                }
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

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                Result result;

                if (response.ResultData is null || response.ResultData?.BirthDate is null)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.TheRequestedInformationWasNotFound);
                    dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();
                    dispatcherMessage.FlowState = false;
                }
                else
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.GetLastConscriptStatusV3}", response.ResultData.BirthDate);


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
    }
}
