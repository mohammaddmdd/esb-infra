using Mediator.Edgham.ChangeGhavaminPin2Card.Helpers;
using Mediator.Edgham.ChangeGhavaminPin2Card.Models;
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
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.Edgham.ChangeGhavaminPin2Card
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                string switchPinBlockKey = dispatcherMessage.ApiOptions["SwitchPinBlockKey"];
                var oldPinDecryption = CommonHelper.DecryptPin(inputRequest.OldPin, inputRequest.CardNumber, switchPinBlockKey, logger);
                var newPinDecryption = CommonHelper.DecryptPin(inputRequest.NewPin, inputRequest.CardNumber, switchPinBlockKey, logger);

                if (oldPinDecryption.Length != 4)
                    throw new MediatorException("PinLengthNotValid", 1038, new List<ErrorItemWithValue> { new ErrorItemWithValue { Code = 1114, ParamName = "OldPin", ParamPath = "OldPin", Values = new List<object> { inputRequest.OldPin } } });
                if (newPinDecryption.Length < 5 || newPinDecryption.Length > 12)
                    throw new MediatorException("PinLengthNotValid", 1038, new List<ErrorItemWithValue> { new ErrorItemWithValue { Code = 1114, ParamName = "NewPin", ParamPath = "NewPin", Values = new List<object> { inputRequest.NewPin } } });

                var outputRequest = OutputRequest.Set(
                    dispatcherMessage.ApiOptions["GhavaminChangeCardPinUserName"],
                    dispatcherMessage.ApiOptions["GhavaminChangeCardPinPassword"],
                    dispatcherMessage.ApiOptions["GhavaminChangeCardPinBranchCode"],
                    inputRequest.CardNumber,
                    CommonHelper.RsaEncryption(oldPinDecryption, dispatcherMessage.ApiOptions["GhavaminChangeCardPinPublicKey"], logger),
                    CommonHelper.RsaEncryption(newPinDecryption, dispatcherMessage.ApiOptions["GhavaminChangeCardPinPublicKey"], logger)
                    );

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException me)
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
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                var message = await requestManager.GetThirdPartyResultMessages("GhvaminChangePinCard", response.ResponseCode);
                var switchEncryptionKey = dispatcherMessage.ApiOptions["SwitchPinBlockKey"];
                dispatcherMessage.EndPointResponse = Result.Set(response, message, switchEncryptionKey, logger).ToJson();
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
