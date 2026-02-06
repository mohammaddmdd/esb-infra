using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Ahkam.AccountInquiry.CalcOrder.Shared;
using Mediator.Ex.Ahkam.AccountInquiry.CalcOrder.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Ahkam.AccountInquiry.CalcOrder.Helpers;

namespace Mediator.Ex.Ahkam.AccountInquiry.CalcOrder
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var apiOptions = dispatcherMessage.ApiOptions;
                var bankId = apiOptions[AccountInquiryConsts.BankId];
                var edghamBankCodes = apiOptions.ContainsKey(AccountInquiryConsts.EdghamBankCodes)
                    ? apiOptions[AccountInquiryConsts.EdghamBankCodes]?.Split(',')
                    : null;
                var ahkamOrganizationValues = dispatcherMessage.StaticValues[AccountInquiryConsts.AhkamOrganizations].Split(',')?.ToList();
                await inputRequest.Validate(requestManager, ahkamOrganizationValues, bankId, edghamBankCodes);

                dispatcherMessage.IsPreMediationStep = true;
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
