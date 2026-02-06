using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Dgt.BusinessAccount.FinalResult.Models;
using Mediator.Ex.Dgt.BusinessAccount.FinalResult.Shares;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Dgt.BusinessAccount.FinalResult
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.MakeCommercialPodDeposit}");

                if (string.IsNullOrEmpty(response))
                    response = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.MakeUnCommercialPodDeposit}");

                if (string.IsNullOrEmpty(response))
                    throw new MediatorException("PodResponseIsEmpty", (int)RsCodeType.UnknownError);

                var inputRequest = response.JsonDeserialize<InputRequest>();
                if (!inputRequest.IsSuccess)
                {
                    var esbRsCodes = dispatcherMessage.ApiOptions[MediatorConst.MappedESBCodesToCbi];
                    GenerateException(esbRsCodes, inputRequest);
                }
                else
                {
                    var result = Result.Set(inputRequest.IsSuccess, false);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }

                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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

        #region PrivateMethods

        private void GenerateException(string esbRsCodes, InputRequest  inputRequest)
        {
            var codes = esbRsCodes.SplitString(",");
            foreach (var code in codes)
            {
                var codeRsCode = code.SplitString(":");
                if (codeRsCode.FirstOrDefault() == inputRequest.RsCode.ToString())
                    throw new MediatorException("PodResponseError", codeRsCode.LastOrDefault().ToSafeInt(), inputRequest.Message);
            }

            throw new MediatorException("PodResponseError", (int)RsCodeType.UnknownError, inputRequest.Message);
        }

        #endregion
    }
}
