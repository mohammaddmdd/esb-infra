using Mediator.Ex.In.Ahkam.AccountBlock.Result.Models;
using Mediator.Ex.In.Ahkam.AccountBlock.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.Ex.In.Ahkam.AccountBlock.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.BLOCKDEPOSITAMOUNT");
                var result = response?.JsonDeserialize<AccountBlockResponse>();

                if (string.IsNullOrWhiteSpace(response) || result.RsCode == 1)
                {
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    dispatcherMessage.SetExtraValue(AhkamConsts.SiaghCalculateResult, string.Empty);
                }
                else
                {
                    var esbAndAhkamCodes = dispatcherMessage.ApiOptions["Ex-AccountBlockResult-MapEsbCodeToAhkam"];
                    var ahkamCodeRsCode = MapToAhkam(result.RsCode, esbAndAhkamCodes);
                    throw new MediatorException(result.Message, ahkamCodeRsCode);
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
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, (int)RsCodeTypes.UnknownError);
            }
        }

        #region Private Methods

        private int MapToAhkam(int rsCode, string esbAndAhkamCodes)
        {
            if (string.IsNullOrEmpty(esbAndAhkamCodes)) return 0;

            var codes = esbAndAhkamCodes.Split(',');
            foreach (var code in codes)
            {
                var codeRsCode = code.Split(':');
                if (codeRsCode.FirstOrDefault() == rsCode.ToString()) return codeRsCode.LastOrDefault().ToSafeInt();
            }

            return 0;
        }

        #endregion
    }
}
