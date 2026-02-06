using Mediator.Ex.Dgt.BusinessAccount.Result.Models;
using Mediator.Ex.Dgt.BusinessAccount.Result.Models.SubModels;
using Mediator.Ex.Dgt.BusinessAccount.Result.Shares;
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

namespace Mediator.Ex.Dgt.BusinessAccount.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var checkCommercialDepositResponse = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.CheckCommercialPodDeposit}");
                if (string.IsNullOrWhiteSpace(checkCommercialDepositResponse))
                    throw new MediatorException("PodResponseIsEmpty", (int)RsCodeType.UnknownError);

                var inputRequest = checkCommercialDepositResponse.JsonDeserialize<InputRequest>();
                if (!inputRequest.IsSuccess)
                {
                    var esbRsCodes = dispatcherMessage.ApiOptions[MediatorConst.MappedESBCodesToCbi];
                    GenerateException(esbRsCodes, inputRequest);
                }
                else
                {
                    var bodyByte = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<BodyByte>();

                    var commercialReq = bodyByte.BusinessStatus == "0" ? MediatorConst.PersonalAccount : MediatorConst.BusinessAccount;

                    if (inputRequest?.ResultData?.Result.DepositState == commercialReq)
                        throw new MediatorException("EqualBusinessStatus", (int)RsCodeType.NewStatusAccountIsTheSameAsPreviousStatusAccount);

                    var jump = bodyByte.BusinessStatus == "1" ? MediatorConst.MakeCommercialPodDeposit : MediatorConst.MakeUnCommercialPodDeposit;

                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals(jump, StringComparison.OrdinalIgnoreCase));

                    var outputRequest = OutputRequest.Set(bodyByte.ShebaID);

                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{jump}", outputRequest.ToSafeJson());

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
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods

        private void GenerateException(string esbRsCodes, InputRequest inputRequest)
        {
            var codes = esbRsCodes.SplitString(",");
            foreach (var code in codes)
            {
                var codeRsCode = code.SplitString(":");
                if (codeRsCode.FirstOrDefault() == inputRequest.RsCode.ToString())
                    throw new MediatorException("PodResponseError", codeRsCode.LastOrDefault().ToSafeInt(), inputRequest.ErrorList);
            }

            throw new MediatorException("PodResponseError", (int)RsCodeType.UnknownError, inputRequest.ErrorList);
        }

        #endregion
    }
}
