using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Dgt.Pod.Podium.GetLastConscriptStatus.Start.Shared;
using Mediator.Ex.Dgt.Pod.Podium.GetLastConscriptStatus.Start.Models;

//ESBEX-3798
namespace Mediator.Ex.Dgt.Pod.Podium.GetLastConscriptStatus.Start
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
                    dispatcherMessage.SetExtraValue("NationalCode", inputRequest.NationalCode);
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
                {
                    var inputRequest = new InputRequest()
                    {
                        BirthDate = response.ResultData.BirthDate,
                        NationalCode = dispatcherMessage.GetExtraValue<string>("NationalCode")
                    };

                    dispatcherMessage.BodyBytes = inputRequest.ToSafeJson().ConvertToBytes();                    
                }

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
