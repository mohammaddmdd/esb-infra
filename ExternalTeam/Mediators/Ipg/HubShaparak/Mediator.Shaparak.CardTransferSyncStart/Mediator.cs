using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Shaparak.CardTransferSyncStart.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Shaparak.CardTransferSyncStart.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.CardTransferSyncStart.Shares.Enums;
using HeaderHelper = Mediator.Shaparak.CardTransferSyncStart.Helpers.HeaderHelper;

namespace Mediator.Shaparak.CardTransferSyncStart
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                await inputRequest.Validate(dispatcherMessage,requestManager);
                inputRequest.SecurityControl ??= dispatcherMessage.ApiOptions[MediatorConst.SecurityControl].ToSafeInt();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SetExtraValue(MediatorConst.IssuerAmount, inputRequest.Amount);
                dispatcherMessage.SetExtraValue(MediatorConst.IssuerTransactionId, inputRequest.TransactionId);
                dispatcherMessage.SetExtraValue(MediatorConst.SpecialNumber, inputRequest.SpecialNumber);
                dispatcherMessage.SetExtraValue(MediatorConst.ShaparakSecurityControl, inputRequest.SecurityControl.ToString());

                dispatcherMessage.IsPreMediationStep = true;
                CalculateHeaders(dispatcherMessage, inputRequest);
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.CardToCardMedaitorName}", outputRequest.ToSafeJson());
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

        #region PRIVATE METHODS

        private void CalculateHeaders(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var localization = (inputRequest.Localization == LanguageType.En) ? MediatorConst.EnLanguage : MediatorConst.FaLanguage;


            var headers = new Dictionary<string, string>()
                {
                    { MediatorConst.AcceptLanguage, localization },
                };
            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }

        #endregion
    }
}
