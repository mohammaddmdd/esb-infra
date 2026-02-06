using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculator.Models;
using Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculator.Shared;
using Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculator.Helpers;

//ESBEX-3795
namespace Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculator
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
                    var paymentId = dispatcherMessage.GetExtraValue<string>(MediatorConst.SitaadSaftehV1PaymentId);
                    var promissoryId = dispatcherMessage.GetExtraValue<string>(MediatorConst.SitaadSaftehV1PromissoryId);
                    var unSignedPdf = dispatcherMessage.GetExtraValue<string>(MediatorConst.SitaadSaftehV1UnSignedPdf);
                    var promissoryPublishOutputRequest = PromissoryPublishOutputRequest.Create(inputRequest, bankSignInputRequest.ResultData, paymentId.ToSafeLong(), promissoryId, unSignedPdf);

                    var newTrxId = await GenerateTrxId(dispatcherMessage, requestManager, inputRequest.TransactionId);
                    dispatcherMessage.SetExtraValue("Ex-Safteh-SatnaTransactionId", newTrxId);
                    promissoryPublishOutputRequest.SatnaTransactionId = newTrxId;

                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.PromissoryPublishFinalize}", promissoryPublishOutputRequest.ToSafeJson());

                    var destionationDepNum = dispatcherMessage.ApiOptions[MediatorConst.SaftehShebaNumber];
                    var recieverName = dispatcherMessage.ApiOptions[MediatorConst.SaftehRecieverName];
                    var recieverlastName = dispatcherMessage.ApiOptions[MediatorConst.SaftehRecieverLastName];

                    var satnaSourceDepNum = CommonHelper.GetConfig(dispatcherMessage, "Ex-Safteh-SatnaSourceDepNum");
                    var isPod = CommonHelper.IsPodIban(dispatcherMessage, inputRequest.SourceDepNum);

                    if (!string.IsNullOrWhiteSpace(satnaSourceDepNum) && isPod)                        
                    {
                        logger.MediatorInFlowCatch($"SaftehSatnaSourceDepNum: {satnaSourceDepNum} - DigitalSourceDep: {inputRequest.SourceDepNum} - Amount: {inputRequest.Amount}");
                        inputRequest.SourceDepNum = satnaSourceDepNum;
                        
                        if (!string.IsNullOrWhiteSpace(inputRequest.CommissionDepositNumber))
                            inputRequest.CommissionDepositNumber = satnaSourceDepNum;

                        if (!string.IsNullOrWhiteSpace(inputRequest.SenderReturnDepositNumber))
                            inputRequest.SenderReturnDepositNumber = satnaSourceDepNum;
                    }

                    var satnaOutputRequest = SatnaOutputRequest.Create(inputRequest, destionationDepNum, recieverName, recieverlastName, newTrxId, isPod);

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

        public static async Task<string> GenerateTrxId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string trxId)
        {
            var parts = trxId.Split('-');

            if (parts.Length == 0)
                throw new MediatorException("Invalid TransactionId", 0);

            parts[1] = parts[1] + "|Safteh";
            DateTime dateTime = DateTime.ParseExact(parts[2], "yyyyMMddHHmmssfff", System.Globalization.CultureInfo.InvariantCulture);

            var (isSuccess, newTrxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, parts[1], dateTime);

            if (!isSuccess)
                throw new MediatorException("Error in transactionId creation", 0);

            return newTrxId;
        }
    }
}