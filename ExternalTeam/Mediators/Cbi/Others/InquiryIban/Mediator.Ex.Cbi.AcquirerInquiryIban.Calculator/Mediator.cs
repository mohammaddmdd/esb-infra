using Mediator.Ex.Cbi.AcquirerInquiryIban.Calculator.Helpers;
using Mediator.Ex.Cbi.AcquirerInquiryIban.Calculator.Models;
using Mediator.Ex.Cbi.AcquirerInquiryIban.Calculator.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;

//ESBEX-3909, 4086, 4109, 4215
namespace Mediator.Ex.Cbi.AcquirerInquiryIban.Calculator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var govIbanPaterns = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.GovIbanPaterns, "010")?.SplitString(",");
                var isGovernmentIban = govIbanPaterns.Any(a => a.Equals(inputRequest.Iban.Substring(4, 3), StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(inputRequest.PaymentCode);

                logger.LogInformation($"IsGov In Calculator: {isGovernmentIban}");

                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.AcquirerInquiryIban}");
                var acquirerInquiryIbanResponse = body?.JsonDeserialize<Response>();

                logger.LogInformation($"AcquirerInquiryIbanResponse IsSuccess Is: {acquirerInquiryIbanResponse?.IsSuccess}");
                logger.LogInformation($"AcquirerInquiryIbanResponse PaymentCode Is: {acquirerInquiryIbanResponse?.ResultData?.PaymentCode.ToSafeString()}");

                var paymentCode = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PaymentCode, "1");

                if (isGovernmentIban && acquirerInquiryIbanResponse?.IsSuccess == true && (acquirerInquiryIbanResponse?.ResultData?.PaymentCode == paymentCode))
                {
                    dispatcherMessage.SetExtraValue(MediatorConst.AcquirerInquiryIsGovernmentIban, true);
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                    dispatcherMessage.EndPointResponse = acquirerInquiryIbanResponse.ToSafeJson();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnKnownError);
            }
        }

    }
}
