using Mediator.Ex.In.Ahkam.AccountBlock.Order.Models;
using Mediator.Ex.In.Ahkam.AccountBlock.Order.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Ex.In.Ahkam.AccountBlock.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var dateNow = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");
                var letterTitle = dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-LetterTitle"];
                var haspassword = dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-Haspassword"].ToSafeBool();
                var letterCause = dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-LetterCause"];
                var swiftCode = dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-SwiftCode"];
                var letterContext = dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-LetterContext"];
                var contextImage = dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-ContextImage"];
                var password = dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-Password"];

                var pureBlockModel = PureBlockAccount.Set(swiftCode, letterTitle, haspassword, letterCause, dateNow, dateNow,
                    inputRequest.LetterNumber, letterContext, inputRequest.DueDate, contextImage, password);

                var outputRequest = OutputRequest.Create(inputRequest, pureBlockModel);
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = AhkamConsts.JsonContentType;

                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.IN.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT", outputRequest.ToSafeJson());
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.SEPAH.GETSEPAHARZIACCOUNT", inputRequest.AccountNumber);
                dispatcherMessage.SetExtraValue("PersonType", inputRequest.PersonType);
                dispatcherMessage.SetExtraValue("DepositNumberOrIBAN", "IR" + inputRequest.AccountNumber);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}
