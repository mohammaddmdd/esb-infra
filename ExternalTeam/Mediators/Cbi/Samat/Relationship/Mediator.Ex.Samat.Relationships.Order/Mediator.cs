using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Samat.Relationships.Order.Models;
using Mediator.Ex.Samat.Relationships.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Samat.Relationships.Order.Helpers;

//ESBEX-4003
namespace Mediator.Ex.Samat.Relationships.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var version = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Version);
                if (!string.IsNullOrWhiteSpace(version) && version == "3")
                    SetPreMediationStep(dispatcherMessage, MediatorConst.RelationshipsV3);
                
                else 
                    dispatcherMessage.MediatorNamespaces.Remove(MediatorConst.RelationshipsV3);
                
                dispatcherMessage.IsPreMediationStep = true;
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

        #region PrivateMethod
        private static void SetPreMediationStep(DispatcherMessage dispatcherMessage, string namespaceName) =>

            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces
                .FindIndex(ns => ns.Equals(namespaceName, StringComparison.OrdinalIgnoreCase));

        #endregion
    }
}
