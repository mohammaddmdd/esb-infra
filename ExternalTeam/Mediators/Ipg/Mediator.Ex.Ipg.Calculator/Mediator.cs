using Microsoft.Extensions.Logging;
using Mediator.Ex.Ipg.Calculator.Models;
using Mediator.Ex.Ipg.Calculator.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text.Json;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Enums;

//ESBEX-3926
namespace Mediator.Ex.Ipg.Calculator
{
    public class Mediator : ISingleFlowMediator
    {
        private const string IpgNamespace = "Mediator.IPG";
        private const string IpgResultNamespace = "Mediator.IPG.Result";
        private const string IpgReportNamespace = "Mediator.IPG.Report";

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var trxId = dispatcherMessage.GetExtraValue<string>("ShaparakTransactionId");                
                if (!string.IsNullOrEmpty(trxId) && dispatcherMessage.RequestResponse.RequestUri.AbsolutePath.Contains("reversal", StringComparison.OrdinalIgnoreCase))
                {
                    dispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest { TransactionId = trxId, TransKind = TransactionKind.PayOrder }.ToJson());
                }

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                string userClaim = string.Empty;
                if (!string.IsNullOrWhiteSpace(inputRequest.TransactionId) &&
                    (dispatcherMessage.RequestResponse.RequestUri.AbsolutePath.Contains("reverse", StringComparison.OrdinalIgnoreCase) ||
                     dispatcherMessage.RequestResponse.RequestUri.AbsolutePath.Contains("reversal", StringComparison.OrdinalIgnoreCase) ||
                     dispatcherMessage.RequestResponse.RequestUri.AbsolutePath.Contains("GetTransactionById", StringComparison.OrdinalIgnoreCase)
                    )
                   )
                {
                    var getTransactionModel = await requestManager.CheckTransactionIdExistanse(inputRequest.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                    userClaim = getTransactionModel?.Response?.UserClaim;
                }

                if (ShouldSkipIpg(dispatcherMessage, inputRequest, userClaim))
                {
                    dispatcherMessage.SetExtraValue("Ex-Shaparak-IsSwitchIpg", true);
                    SetPreMediationStep(dispatcherMessage, dispatcherMessage.RequestResponse.RequestUri.AbsolutePath.Contains("GetTransactionById", StringComparison.OrdinalIgnoreCase) ? IpgReportNamespace : IpgNamespace);
                    return;
                }

                if (!dispatcherMessage.RequestResponse.RequestUri.AbsolutePath.Contains("GetTransactionById", StringComparison.OrdinalIgnoreCase))
                {
                    dispatcherMessage.MediatorNamespaces.Remove(IpgNamespace);
                    dispatcherMessage.MediatorNamespaces.Remove(IpgResultNamespace);
                }
                else
                    dispatcherMessage.MediatorNamespaces.Remove(IpgReportNamespace);


                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private static bool ShouldSkipIpg(DispatcherMessage message, InputRequest inputRequest, string userClaim)
        {
            if (!string.IsNullOrWhiteSpace(userClaim))
            {
                var config = JsonSerializer.Deserialize<Config>(userClaim);
                return config.UseQueue.ToSafeBool();
            }

            if (CommonHelper.GetConfig(message, "SkipIpgStep").ToSafeBool())
                return true;

            var whitelistStr = CommonHelper.GetConfig(message, "IpgWhiteListCardNumber");
            var whitelist = whitelistStr?.SplitString(",");

            return whitelist != null &&
                   whitelist.Any(card =>
                       card.Equals(inputRequest.SourceCardNumber.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private static void SetPreMediationStep(DispatcherMessage dispatcherMessage, string namespaceName)
        {
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces
                .FindIndex(ns => ns.Equals(namespaceName, StringComparison.OrdinalIgnoreCase));
        }

        public class Config
        {
            public string UseQueue { get; set; }
        }
    }
}
