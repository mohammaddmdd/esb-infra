using Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Order.Models;
using Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Order.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Order
{
    /// <summary>
    /// ESBDGT-956
    /// سرویس دریافت اطلاعات سپرده از روی شماره کارت
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var cardInformation = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.MediatorName}".ToUpper());

                if (string.IsNullOrWhiteSpace(cardInformation))
                    throw new MediatorException("DepositInfoByCardNumber.CardInformationIsNull", (int)RsCodeTypes.UnknownError);

                var cardInformationResult = cardInformation.JsonDeserialize<Result>();

                if (!cardInformationResult.IsSuccess || cardInformationResult.RsCode != (int) RsCodeTypes.SuccessResult || cardInformationResult.ResultData == null)
                {
                    dispatcherMessage.EndPointResponse = cardInformation;
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var outputRequest = OutputRequest.Create(cardInformationResult);

                dispatcherMessage.BodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.OrderMediatorName}".ToUpper(), outputRequest);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}
