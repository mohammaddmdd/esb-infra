using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.CardHolderInquirySyncStart.Shared;
using Mediator.Shaparak.CardHolderInquirySyncStart.Models;
using Mediator.Shaparak.CardHolderInquirySyncStart.Helpers;

namespace Mediator.Shaparak.CardHolderInquirySyncStart
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                await inputRequest.Validate(dispatcherMessage, requestManager);

                dispatcherMessage.SetExtraValue(HubConst.IssuerAmount, inputRequest.Amount);
                dispatcherMessage.SetExtraValue(HubConst.IssuerTransactionId, inputRequest.TransactionId);
                dispatcherMessage.SetExtraValue(HubConst.SpecialNumber, inputRequest.SpecialNumber);

                CalculateHeaders(dispatcherMessage, inputRequest);

                var terminalType = GetTerminalType(dispatcherMessage, inputRequest);

                var outputRequest = OutputRequest.Set(inputRequest, terminalType);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.BodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = HubConst.JsonContentType;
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

        #region Private Methods        

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var localization = inputRequest.Localization == LanguageEnum.En ? HubConst.en : HubConst.fa;

            var headersDictionary = new Dictionary<string, string>()
            {
                { HubConst.AcceptLanguage, localization }
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private static readonly Dictionary<int?, ReqTerminalType> IpgTerminalMapping = new()
        {
            {21,ReqTerminalType.MobileBankGPRS}
        };

        public static TerminalType GetTerminalType(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var terminalType = ReqTerminalType.Internal;

            var strTerminalTypeList = CommonHelper.GetConfig(dispatcherMessage, HubConst.TerminalTypeList);

            if (!string.IsNullOrWhiteSpace(strTerminalTypeList))
            {
                Dictionary<string, string> terminalTypeList = strTerminalTypeList.SplitString(",").Select(s => s.SplitString(":")).ToDictionary(key => key[0], val => val[1]);
                var pair = terminalTypeList.FirstOrDefault(p => p.Key == ((int)inputRequest.TerminalType).ToString());

                if (!EqualityComparer<KeyValuePair<string, string>>.Default.Equals(pair, default(KeyValuePair<string, string>)))
                {
                    var strTerminalType = pair.Value;
                    if (Enum.IsDefined(typeof(ReqTerminalType), strTerminalType.ToSafeInt()))
                    {
                        Enum.TryParse(strTerminalType, out ReqTerminalType result);
                        terminalType = result;
                    }
                }
                else if (IpgTerminalMapping.TryGetValue((int)inputRequest.TerminalType, out var newTerminalType))
                    terminalType = newTerminalType;
            }
            else if (IpgTerminalMapping.TryGetValue((int)inputRequest.TerminalType, out var newTerminalType))
                terminalType = newTerminalType;

            return (TerminalType)terminalType;
        }

        #endregion
    }
}
