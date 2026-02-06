using Mediator.Ex.In.BusinessAccount.Result.Models;
using Mediator.Ex.In.BusinessAccount.Result.Models.SubModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Ex.In.BusinessAccount.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var checkCommercialDepositResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.CHECKCOMMERCIALDEPOSIT");
                if (string.IsNullOrWhiteSpace(checkCommercialDepositResponse))
                    throw new MediatorException("CoreResponseIsEmpty", 300);

                var coreResponse = checkCommercialDepositResponse.JsonDeserialize<Response>();
                if (!coreResponse.IsSuccess)
                {
                    var esbRsCodes = dispatcherMessage.ApiOptions["Ex-BusinessAccountResult-MappedESBCodesToCbi"];
                    GenerateException(esbRsCodes, coreResponse);
                }
                else
                {
                    var bodyByte = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<BodyByte>();
                    
                    var isCommercialReq = bodyByte.BusinessStatus == "1";

                    if (coreResponse?.ResultData?.IsCommercialDeposit == isCommercialReq)
                        throw new MediatorException("EqualBusinessStatus", 230);

                    var jump = bodyByte.BusinessStatus == "1" ? "MEDIATOR.IN.CORE.MAKECOMMERCIALDEPOSIT" : "MEDIATOR.IN.CORE.MAKEUNCOMMERCIALDEPOSIT";
                    
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals(jump, StringComparison.OrdinalIgnoreCase));

                    var outputRequest = OutputRequest.Set(bodyByte.ShebaID);

                    dispatcherMessage.SetExtraValue($"REQUEST-{jump}", outputRequest.ToSafeJson());
                                     
                    dispatcherMessage.IsPreMediationStep = true;
                }                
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
                    throw new MediatorException("CoreResponseError", codeRsCode.LastOrDefault().ToSafeInt(), response.ErrorList);
            }

            throw new MediatorException("CoreResponseError", 300, response.ErrorList);
        }

        #endregion
    }
}