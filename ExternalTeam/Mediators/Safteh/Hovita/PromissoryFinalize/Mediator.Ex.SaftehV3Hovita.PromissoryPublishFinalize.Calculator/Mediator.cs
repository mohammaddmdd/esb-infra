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
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculator.Shared;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculator.Models;

//ESBEX-2795
namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var bankSignInputRequest = (dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.BankSignMediator}")?.JsonDeserialize<BankSignInputRequest>()) ?? throw new MediatorException("BankSignResponseIsNotValid", (int)RsCodeType.UnknownError);

                if (!bankSignInputRequest.IsSuccess && bankSignInputRequest.RsCode != (int)RsCodeType.SuccessResult)
                    throw new MediatorException("BankSignResponseIsUnsuccess", (int)RsCodeType.ProblemInBankSignatureTryAgainFewMinutes);
                else if (bankSignInputRequest.ResultData is null)
                    throw new MediatorException("BankSignResultDataIsNull", (int)RsCodeType.UnknownError);
                else
                {
                    var paymentId = dispatcherMessage.GetExtraValue<string>(MediatorConst.HovitaPaymentId);
                    var promissoryId = dispatcherMessage.GetExtraValue<string>(MediatorConst.HovitaPromissoryId);
                    var unSignedPdf = dispatcherMessage.GetExtraValue<string>(MediatorConst.HovitaUnSignedPdf);
                    var promissoryPublishOutputRequest = PromissoryPublishOutputRequest.Create(inputRequest, bankSignInputRequest.ResultData, paymentId.ToSafeLong(), promissoryId, unSignedPdf);
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.PromissoryPublishFinalize}", promissoryPublishOutputRequest.ToSafeJson());

                    var destionationDepNum = dispatcherMessage.ApiOptions[MediatorConst.SaftehShebaNumber];
                    var recieverName = dispatcherMessage.ApiOptions[MediatorConst.SaftehRecieverName];
                    var recieverlastName = dispatcherMessage.ApiOptions[MediatorConst.SaftehRecieverLastName];

                    var satnaOutputRequest = SatnaOutputRequest.Create(inputRequest, destionationDepNum, recieverName, recieverlastName);

                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.TransferSatnaRequest}", satnaOutputRequest.ToSafeJson());
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                }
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