using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.CustomerActivation.Order.Models;
using Mediator.Ex.Chakad.CustomerActivation.Order.Shares;

namespace Mediator.Ex.Chakad.CustomerActivation.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                ValidateAccessToken(dispatcherMessage);
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var isOrgan = !string.IsNullOrWhiteSpace(inputRequest.OrganizationNationalCode);
                var nationalCode = isOrgan ? inputRequest.OrganizationNationalCode : inputRequest.CustomerNationalCode;
                inputRequest.RequestId = $"{nationalCode}-{inputRequest.RequestId}-{DateTime.Now.ToString(MediatorConst.ReqDateTimeFormat)}";                
                 
                dispatcherMessage.BodyBytes = inputRequest.ToSafeJson().ConvertToBytes();
               
                var outputRequests = new List<OutputRequest>() { OutputRequest.Create(inputRequest.CustomerNationalCode) };
                if (isOrgan)
                    outputRequests.Add(OutputRequest.Create(inputRequest.OrganizationNationalCode));
                
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.ProxySelfCallMediatorName}", outputRequests.ToSafeJson());
                dispatcherMessage.SetExtraValue(MediatorConst.ActivationAccessToken, dispatcherMessage.RequestHeaders[MediatorConst.AccessToken].First());
                dispatcherMessage.SetExtraValue(MediatorConst.SSORequestId, inputRequest.RequestId);
                dispatcherMessage.RequestHeaders.Remove(MediatorConst.AccessToken);
                dispatcherMessage.IsPreMediationStep = true;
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

        #region PRIVATE METHODS

        private void ValidateAccessToken(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue(MediatorConst.AccessToken, out var accessToken) || string.IsNullOrWhiteSpace(accessToken.FirstOrDefault()))
                throw new MediatorException("InvalidInput", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.NoValueHasBeenSentForTheMandatoryInputParameter, ParamName = MediatorConst.AccessToken, ParamPath = MediatorConst.Header } });
        }

        #endregion
    }
}