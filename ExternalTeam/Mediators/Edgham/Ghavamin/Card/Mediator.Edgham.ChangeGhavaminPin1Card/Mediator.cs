using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Edgham.ChangeGhavaminPin1Card.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Edgham.ChangeGhavaminPin1Card.Helpers;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;

namespace Mediator.Edgham.ChangeGhavaminPin1Card
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var switchPinBlockKey = dispatcherMessage.ApiOptions["SwitchPinBlockKey"];
                var oldPinDecryption = CommonHelper.PinBlockDecrypting(inputRequest.OldPin, inputRequest.CardNumber, switchPinBlockKey, logger);
                var newPinDecryption = CommonHelper.PinBlockDecrypting(inputRequest.NewPin, inputRequest.CardNumber, switchPinBlockKey, logger);

                if (oldPinDecryption.Length != 4)
                    throw new MediatorException("PinLengthNotValid", 1038, new List<ErrorItemWithValue> { new ErrorItemWithValue { Code = 1114, ParamName = "OldPin", ParamPath = "OldPin", Values = new List<object> { inputRequest.OldPin } } });
                if (newPinDecryption.Length != 4)
                    throw new MediatorException("PinLengthNotValid", 1038, new List<ErrorItemWithValue> { new ErrorItemWithValue { Code = 1114, ParamName = "NewPin", ParamPath = "NewPin", Values = new List<object> { inputRequest.NewPin } } });

                var outputRequest = OutputRequest.Create(
                    dispatcherMessage.ApiOptions["GhavaminChangeCardPinUserName"],
                    dispatcherMessage.ApiOptions["GhavaminChangeCardPinPassword"],
                    dispatcherMessage.ApiOptions["GhavaminChangeCardPinBranchCode"],
                    inputRequest.CardNumber,
                    CommonHelper.RsaEncryption(oldPinDecryption, dispatcherMessage.ApiOptions["GhavaminChangeCardPinPublicKey"], logger),
                    CommonHelper.RsaEncryption(newPinDecryption, dispatcherMessage.ApiOptions["GhavaminChangeCardPinPublicKey"], logger)
                    );

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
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
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetThirdPartyResultMessages("GhvaminChangePinCard", response.ResponseCode)).ToJson();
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
