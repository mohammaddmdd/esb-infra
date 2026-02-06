using Mediator.Ex.Chakad.PersistElecCheque.Order.Models;
using Mediator.Ex.Chakad.PersistElecCheque.Order.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Ex.Chakad.PersistElecCheque.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.ChequeIssueInputRequest}");
                if (string.IsNullOrWhiteSpace(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();
                inputRequest.Cheque.Validate();
                dispatcherMessage.SetExtraValue($"NotifKind", (int)inputRequest.Cheque.NotifKind);
                
                //For ChequeIssueSync
                if (dispatcherMessage.GetExtraValue<bool>("IsPod"))
                {
                    var ssoSignNamadByUserIdInputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.SignNamadByUserIdMediatorName}")?.JsonDeserialize<SignNamadByUserIdInputRequest>();

                    if (ssoSignNamadByUserIdInputRequest is null)
                        throw new MediatorException("SsoSignNamadByUserIdResponseIsNull", 4129);

                    if (!ssoSignNamadByUserIdInputRequest.IsSuccess)
                        throw new MediatorException("SsoSignNamadByUserIdResponseIsUnsuccess", 4129);

                    if (string.IsNullOrWhiteSpace(ssoSignNamadByUserIdInputRequest.ResultData?.Signature))
                        throw new MediatorException("SsoSignNamadByUserIdResponseInvalidSignature", 3142);


                    var (isSuccess, tid) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, inputRequest.Cheque.SayadId, DateTime.Now);

                    if (!isSuccess)
                        throw new MediatorException("GenerateTransactionIdBySpecialNumberUnsuccess", 1038);

                    var header = $"{dispatcherMessage.ApiOptions[MediatorConst.SignHeader]}\n";
                    var footer = $"\n{dispatcherMessage.ApiOptions[MediatorConst.SignFooter]}";

                    inputRequest.Sign.Cms = $"{(string.IsNullOrWhiteSpace(header) ? string.Empty : header)}{ssoSignNamadByUserIdInputRequest.ResultData.Signature}{(string.IsNullOrWhiteSpace(footer) ? string.Empty : footer)}";
                    inputRequest.TransactionId = tid;

                    //dispatcherMessage.SecondaryBodyBytes = inputRequest.ToSafeJson().ConvertToBytes();

                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.ChequeIssueMediatorName}", inputRequest.ToSafeJson());
                    dispatcherMessage.SetExtraValue(MediatorConst.ChequeIssueInputRequest, body);
                }

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.SetExtraValue("ChequeIssueInputRequest", body);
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