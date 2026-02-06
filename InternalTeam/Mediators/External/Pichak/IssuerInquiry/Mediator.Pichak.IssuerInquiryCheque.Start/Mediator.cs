using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Pichak.IssuerInquiryCheque.Start
{
  public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<IssuerInquiry>();
                CheckRequestModel(model);

                dispatcherMessage.SetExtraValue("NationalCode", model.NationalId);
                dispatcherMessage.SetExtraValue("SayadId", model.SayadId);

                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                throw new MediatorException(ex.Message, ex.RsCode);
            }
            catch (Exception ex)
            {
                throw new MediatorException(ex.Message, 0);
            }
        }

        private static void CheckRequestModel(IssuerInquiry model)
        {
            if (model.SayadId.Length > 16)
                throw new MediatorException("اطلاعات ورودي اشتباه مي باشد.", 1038);
        }
    }
}
