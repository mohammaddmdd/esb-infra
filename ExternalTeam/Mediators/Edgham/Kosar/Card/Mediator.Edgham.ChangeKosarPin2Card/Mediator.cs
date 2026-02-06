using Mediator.Edgham.ChangeKosarPin2Card.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Edgham.ChangeKosarPin2Card
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                await requestModel.ValidateRequestAsync(requestManager, dispatcherMessage);

                string switchPinBlockKey = dispatcherMessage.ApiOptions["SwitchPinBlockKey"];
                var oldPinDecrypted = CommonHelper.DecryptPin(requestModel.OldPin, requestModel.CardNumber, switchPinBlockKey, logger);
                var newPinDecrypted = CommonHelper.DecryptPin(requestModel.NewPin, requestModel.CardNumber, switchPinBlockKey, logger);

                var oldPinEncrypted = CommonHelper.RSAEncryptPin(dispatcherMessage, oldPinDecrypted, logger);
                var newPinEncrypted = CommonHelper.RSAEncryptPin(dispatcherMessage, newPinDecrypted, logger);

                var outputRequest = OutputRequestModel.Set(requestModel.CardNumber, oldPinEncrypted, newPinEncrypted).ToJson();

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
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
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = await requestManager.GetThirdPartyResultMessages("Kosar", response.RsCode.ToString());
                var switchEncryptionKey = dispatcherMessage.ApiOptions["SwitchPinBlockKey"];
                dispatcherMessage.EndPointResponse = ResultModel.CreateResponse(response, message, switchEncryptionKey, logger).ToJson();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.FlowState = false;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
