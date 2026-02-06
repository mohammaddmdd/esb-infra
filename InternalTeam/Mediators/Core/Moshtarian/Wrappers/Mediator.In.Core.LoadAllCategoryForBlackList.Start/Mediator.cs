using Mediator.In.Core.LoadAllCategoryForBlackList.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.In.Core.LoadAllCategoryForBlackList.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.IsPreMediationStep = true;
                bool useInStep = true;
                dispatcherMessage.SetExtraValue("useInStep", useInStep);
                if (!string.IsNullOrWhiteSpace(requestModel.CategoryName))
                {
                    if (!Enum.TryParse(requestModel.CategoryName.ToLower(), out CategoryType categoryName))
                    {
                        dispatcherMessage.FlowState = false;
                        throw new MediatorException("Invalid Data Format", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "Type" } });
                    }
                    switch (categoryName)
                    {
                        case CategoryType.reason:
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.LoadReasonForBlackList");
                            break;
                        case CategoryType.restriction:
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.LoadRestrictionForBlackList");
                            break;
                        case CategoryType.reference:
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.LoadReferenceForBlackList");
                            break;
                        default:
                            throw new MediatorException("Invalid Data Format", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "CategoryName" } });
                    }
                }
                else
                {
                    dispatcherMessage.FlowState = false;
                    throw new MediatorException("Invalid Data Format", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "CategoryName" } });
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowException", ex);
                throw new MediatorException("InflowException", 0);
            }
        }


    }
}
