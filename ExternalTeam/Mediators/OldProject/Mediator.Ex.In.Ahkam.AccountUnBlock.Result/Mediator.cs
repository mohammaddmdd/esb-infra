using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.Ahkam.AccountUnBlock.Result.Models;

namespace Mediator.Ex.In.Ahkam.AccountUnBlock.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {            
            try
            {
                var response = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.UNBLOCKDEPOSITAMOUNT");
                var result = response?.JsonDeserialize<InputRequest>();
                if (string.IsNullOrWhiteSpace(response) || result.RsCode == 1)
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", string.Empty);
                else
                {
                    logger.MediatorInFlowData($"RsCode:{result.RsCode}");

                    var mappedESBCodesToAhkam = dispatcherMessage.ApiOptions["Ex-AccountUnBlockResult-MappedESBCodesToAhkam"];

                    var ahkamCode = MapToAhkam(result.RsCode, mappedESBCodesToAhkam, logger);

                    logger.MediatorInFlowData($"ErrorCode:{ahkamCode}");

                    throw new MediatorException(result.Message, ahkamCode);
                }
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, 0);
            }
        }

        #region Private Method

        private int MapToAhkam(int rsCode, string mappedESBCodesToAhkam, ILogger logger)
        {
            if (string.IsNullOrEmpty(mappedESBCodesToAhkam))
            {
                logger.MediatorInFlowData("MappedESBCodesToAhkamEmpty");
                return 0;
            }

            var mappings = mappedESBCodesToAhkam.SplitString(",")
                                                .Select(map => map.SplitString(":"))
                                                .ToDictionary(key => key[0], value => value[1]);

            if (!mappings.TryGetValue(rsCode.ToSafeString(), out var ahkamCode))
            {
                logger.MediatorInFlowData("MappedESBCodesToAhkamNotMatch");
                return 0;
            }

            return ahkamCode.ToSafeInt();
        }

        #endregion
    }
}