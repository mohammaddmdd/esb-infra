using Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result.Models.GetPersonnelInfoModels;
using Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result.Models.UsersIdentityModels;
using Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;
using ResultModel = Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result.Models.Result;

namespace Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result
{
    /// <summary>
    /// ESBDGT-661 
    /// دریافت اطلاعات کارمندان بانک با استفاده از SSOID پادی
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var getPersonnelInfoResult = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.GetPersonnelInfoMediator.ToUpper()}").JsonDeserialize<GetPersonnelInfoResult>();
                var usersIdentityResult = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.UsersIdentityMediator.ToUpper()}").JsonDeserialize<UsersIdentityResult>();

                if (!(getPersonnelInfoResult.ResultData?.Any()).GetValueOrDefault(false))
                {
                    usersIdentityResult = null;
                    getPersonnelInfoResult.RsCode = (int)RsCodeTypes.RecordNotFoundGeneral;
                    getPersonnelInfoResult.IsSuccess = true;
                }

                dispatcherMessage.EndPointResponse = ResultModel.Create(getPersonnelInfoResult, usersIdentityResult).ToSafeJson();
                dispatcherMessage.FlowState = false;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}