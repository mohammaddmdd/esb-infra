using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Edgham.ChangeKosarPin1Card.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Edgham.ChangeKosarPin1Card.Helpers;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Edgham.ChangeKosarPin1Card
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger,
            IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel =
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                await inputRequestModel.Validate(requestManager, dispatcherMessage);

                // PinDecryption by "PIN Block format 0"

                var switchPinBlockKey =
                    dispatcherMessage.ApiOptions[KosarConst.SwitchPinblockKey];
                var oldPinDecryption = CommonHelper.PinBlockDecrypting(inputRequestModel.OldPin,
                    inputRequestModel.CardNumber, switchPinBlockKey, logger);
                var newPinDecryption = CommonHelper.PinBlockDecrypting(inputRequestModel.NewPin,
                    inputRequestModel.CardNumber, switchPinBlockKey, logger);

                //PinEncryption() --> "Use RSA Algorithm"
                var outputRequestModel = OutputRequestModel.Set(inputRequestModel.CardNumber,
                    CommonHelper.RsaEncryption(dispatcherMessage, oldPinDecryption, logger), CommonHelper.RsaEncryption(dispatcherMessage, newPinDecryption, logger));

                dispatcherMessage.SecondaryBodyBytes = outputRequestModel.ConvertToBytes();
                dispatcherMessage.ContentType = KosarConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeType.UnknownError);
            }
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger,
            IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

                //map to ESB
                var thirdPartyMessage = await requestManager.GetThirdPartyResultMessages(KosarConst.SourceName,
                    response.RsCode.ToSafeString());

                dispatcherMessage.EndPointResponse = ResultModel.Set(response, thirdPartyMessage);
                dispatcherMessage.ContentType = KosarConst.JsonContentType;
                dispatcherMessage.FlowState = false;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeType.UnknownError);
            }
        }
    }
}