using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.In.Ahkam.AccountInquiry.Order.Shared;
using Mediator.Ex.In.Ahkam.AccountInquiry.Order.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.Ahkam.AccountInquiry.Order.Helpers;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = AccountInquiryConsts.JsonContentType;
                dispatcherMessage.SetExtraValue(AccountInquiryConsts.PersonType, inputRequest.PersonType);
                dispatcherMessage.SetExtraValue(AccountInquiryConsts.DepositNumberOrIBAN, $"{AccountInquiryConsts.IR}{inputRequest.AccountNumber}");
                dispatcherMessage.SetExtraValue(AccountInquiryConsts.GetSepahArziAccount, inputRequest.ToJson());
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)AhkamRscodeType.UnknownError);
            }
        }
    }
}
