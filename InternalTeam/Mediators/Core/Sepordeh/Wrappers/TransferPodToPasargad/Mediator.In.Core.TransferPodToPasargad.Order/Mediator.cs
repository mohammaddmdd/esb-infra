using Jose;
using Mediator.In.Core.TransferPodToPasargad.Order.Models;
using Mediator.In.Core.TransferPodToPasargad.Order.Models.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.TransferPodToPasargad.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var mainInput = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();


                //if (dispatcherMessage.GetConfig("TransferType").ToUpper() == TransferType.WITHDRAWFROMACCOUNT.ToString())
                //    logger.MediatorInFlowData($"TransferTypeIs: {dispatcherMessage.GetConfig("TransferType")}.");
                ValidationHelper.HeaderValidation(dispatcherMessage); 
                ValidationHelper.DetailTypeValidation(mainInput);
                var accountMapping = dispatcherMessage.GetConfig("ESB-In-TransferAccountMap");
                if (string.IsNullOrEmpty(accountMapping))
                    throw new MediatorException("AccountMapConfigIsEmpty", 0);

                var map = accountMapping.JsonDeserialize<List<TransferTypeMapping>>();
                var transitionalData = map.FirstOrDefault(m => 
                m.TransferType.ToUpperInvariant() == dispatcherMessage.GetConfig("TransferType").ToUpper());

                
                ValidationHelper.ProperityValidationBasedOnTransferType(transitionalData.TransferType, mainInput);


                //var token = dispatcherMessage.RequestHeaders["accessToken"].FirstOrDefault();
                //var  tokenString = Base64Url.Decode(token.SplitString(".")[1]).ConvertToString();
                //var tokenObj = tokenString.JsonDeserialize<Dictionary<string, object>>();
                //string personnelCode = null; 
                //tokenObj.TryGetValue("user_info", out var userInfoObj);
                //if (userInfoObj !=null )
                //{
                //    var userInfo = userInfoObj.ToSafeString().JsonDeserialize<Dictionary<string, string>>();
                //    userInfo.TryGetValue("personnel_code", out personnelCode); 
                //}

                OutputValueHelper.OutputValueBasedOnTransferType(dispatcherMessage, mainInput, transitionalData, logger);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.FlowState = true;


            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
    }
}
