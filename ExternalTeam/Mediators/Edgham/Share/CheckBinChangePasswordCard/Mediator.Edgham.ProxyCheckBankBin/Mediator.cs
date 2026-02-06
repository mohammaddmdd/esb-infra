using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;

namespace Mediator.Edgham.ProxyCheckBankBin
{
    public class Mediator : ISingleFlowMediator
    {
        private const string Kosar = "kosar";
        private const string Ghavamin = "ghavamin";
        private const string Ansar = "ansar";
        private const string Hekamt = "hekamt";
        private const string Mehr = "mehr";

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();
                var bankBinMappings = dispatcherMessage.ApiOptions["IntegrationBanksBIN"]
                               .SplitString(";")
                               .Select(map => map.SplitString(":"))
                               .ToDictionary(d => d[0].ToLower(), d => d[1].SplitString(","));

                var bankName = bankBinMappings.SingleOrDefault(i => i.Value.Contains(inputRequest.BankBIN)).Key;

                switch (bankName)
                {
                    case Kosar:
                        logger.MediatorInFlowData($"Change Kosar {(inputRequest.ChangePasswordType == 0 ? "firstPin" : "secondPin")}");
                        SetKosarMediatorIndex(dispatcherMessage, inputRequest);                        
                        break;
                    case Ghavamin:
                        logger.MediatorInFlowData($"Change Ghavamin {(inputRequest.ChangePasswordType == 0 ? "firstPin" : "secondPin")}");
                        SetGhavaminMediatorIndex(dispatcherMessage, inputRequest);
                        break;
                    default:
                        throw new MediatorException("Invalid BankBIN", 1038, new List<ErrorItem> { new ErrorItem() { Code = 2125, ParamName = "CardNumber", ParamPath = "CardNumber" } });
                }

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

        #region PrivateMethods

        private void SetKosarMediatorIndex(DispatcherMessage dispatcherMessage, Request requestModel)
        {
            dispatcherMessage.MediatorIndex = requestModel.ChangePasswordType switch
            {
                0 => dispatcherMessage.MediatorNamespaces.FindIndex(m => m.Equals("Mediator.Edgham.ChangeKosarPin1Card", StringComparison.OrdinalIgnoreCase)),
                1 => dispatcherMessage.MediatorNamespaces.FindIndex(m => m.Equals("Mediator.Edgham.ChangeKosarPin2Card", StringComparison.OrdinalIgnoreCase)),
                _ => throw new MediatorException("Invalid ChangePasswordType", 1038, new List<ErrorItem> { new ErrorItem() { Code = 1194, ParamName = "ChangePasswordType", ParamPath = "ChangePasswordType" } }),
            };
        }

        private void SetGhavaminMediatorIndex(DispatcherMessage dispatcherMessage, Request requestModel)
        {
            dispatcherMessage.MediatorIndex = requestModel.ChangePasswordType switch
            {
                0 => dispatcherMessage.MediatorNamespaces.FindIndex(m => m.Equals("Mediator.Edgham.ChangeGhavaminPin1Card", StringComparison.OrdinalIgnoreCase)),
                1 => dispatcherMessage.MediatorNamespaces.FindIndex(m => m.Equals("Mediator.Edgham.ChangeGhavaminPin2Card", StringComparison.OrdinalIgnoreCase)),
                _ => throw new MediatorException("Invalid ChangePasswordType", 1038, new List<ErrorItem> { new ErrorItem() { Code = 1194, ParamName = "ChangePasswordType", ParamPath = "ChangePasswordType" } }),
            };
        }

        #endregion
    }
}
