using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.In.Ahkam.AccountUnBlock.Order.Models;
using Mediator.Ex.In.Ahkam.AccountUnBlock.Order.Helpers;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.In.Ahkam.AccountUnBlock.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = body.JsonDeserialize<InputRequest>();

                var dateNow = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");
                var deadlineDate = PersianDateTimeHelper.Now.AddDays(1).ToString("yyyy/MM/dd");
                var password = dispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-Password"];
                var swiftCode = dispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-SwiftCode"];
                var letterTitle = dispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-LetterTitle"];
                var letterCause = dispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-LetterCause"];
                var contextImage = dispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-ContextImage"];
                var letterContext = dispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-LetterContext"];
                var haspassword = dispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-Haspassword"].ToSafeBool();

                var pureUnblockRequest = PureUnblockRequest.Set(dateNow, letterTitle, letterContext, dateNow
                                         , deadlineDate, letterCause, contextImage, swiftCode, haspassword, password);
                var outputRequest = OutputRequest.Create(inputRequest, pureUnblockRequest);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = "application/json";

                dispatcherMessage.SetExtraValue("UnBlockDepositRequest", body);
                dispatcherMessage.SetExtraValue("PersonType", inputRequest.PersonType);
                dispatcherMessage.SetExtraValue("DepositNumberOrIBAN", "IR" + inputRequest.AccountNumber);
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.SEPAH.GETSEPAHARZIACCOUNT", inputRequest.AccountNumber);
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.IN.AHKAM.ACCOUNTINQUIRY.UNBLOCK.RESULT", outputRequest.ToSafeJson());
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, 0);
            }
        }
    }
}