using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.In.BusinessAccount.FinalResult.Models;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.In.BusinessAccount.FinalResult
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IN.CORE.MAKECOMMERCIALDEPOSIT");

                if (string.IsNullOrEmpty(response))
                    response = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IN.CORE.MAKEUNCOMMERCIALDEPOSIT");

                if (string.IsNullOrEmpty(response))
                    throw new MediatorException("CoreResponseIsEmpty", 300);

                var coreResponse = response.JsonDeserialize<Response>();
                if (!coreResponse.IsSuccess)
                {
                    var esbRsCodes = dispatcherMessage.ApiOptions["Ex-BusinessAccountResult-MappedESBCodesToCbi"];
                    GenerateException(esbRsCodes, coreResponse);
                }
                else
                {
                    var result = Result.Set(coreResponse.IsSuccess, false);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }

                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 300);
            }
        }

        #region PrivateMethods

        private void GenerateException(string esbRsCodes, Response response)
        {
            var codes = esbRsCodes.SplitString(",");
            foreach (var code in codes)
            {
                var codeRsCode = code.SplitString(":");
                if (codeRsCode.FirstOrDefault() == response.RsCode.ToString())
                    throw new MediatorException("CoreResponseError", codeRsCode.LastOrDefault().ToSafeInt(), response.Message);
            }

            throw new MediatorException("CoreResponseError", 300, response.Message);
        }

        #endregion
    }
}
