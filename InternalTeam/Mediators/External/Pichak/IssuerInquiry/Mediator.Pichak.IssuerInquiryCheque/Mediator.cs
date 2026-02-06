using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Newtonsoft.Json;


namespace Mediator.Pichak.IssuerInquiryCheque
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var sayadId = dispatcherMessage.GetExtraValue<string>("SayadId");
                var nationalCode = dispatcherMessage.GetExtraValue<string>("NationalCode");
                var result = dispatcherMessage.GetExtraValue<string>("ResultData");

                var requestModel = result.JsonDeserialize<RequestModel>();
                if (requestModel.RsCode == "1" && requestModel.IsSuccess == true)
                {
                    Enum.TryParse(requestModel.ResultData.CustomerType, out Type customerType);
                    var request = new
                    {
                        ShahabId = requestModel.ResultData.Shahab,
                        SayadId = sayadId,
                        IdCode = nationalCode,
                        IdType = (int)customerType,

                    }.ToJson();
                    dispatcherMessage.SetExtraValue("RequestModel", request);
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    dispatcherMessage.EndPointResponse = result;

                }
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

    }
}
