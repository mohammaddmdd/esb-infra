using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Safteh.SettlementFinalize.Calculator.Shares;
using Mediator.Ex.Safteh.SettlementFinalize.Calculator.Models;
using Mediator.Ex.Safteh.SettlementFinalize.Calculator.Models.SubModels;

namespace Mediator.Ex.Safteh.SettlementFinalize.Calculator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var bankSign = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.BankSignMediator}")?.JsonDeserialize<BankSignInputRequest>();

                if (bankSign == null)
                    throw new MediatorException("BankSignResponseIsNotValid", (int)RsCodeType.InvalidServerResponse);

                if (!bankSign.IsSuccess && bankSign.RsCode != (int)RsCodeType.SuccessResult)
                    throw new MediatorException("BankSignResponseIsUnsuccess", (int)RsCodeType.ProblemInBankSignatureTryAgainFewMinutes);
                else
                {
                    if (bankSign.ResultData == null)
                        throw new MediatorException("BankSignResultDataIsNull", (int)RsCodeType.InvalidServerResponse);

                    var outputRequest = OutputRequest.Create(inputRequest, bankSign.ResultData);
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.SettlementFinalizeMediator}", outputRequest.ToSafeJson());
                    dispatcherMessage.IsPreMediationStep = true;
                }
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
