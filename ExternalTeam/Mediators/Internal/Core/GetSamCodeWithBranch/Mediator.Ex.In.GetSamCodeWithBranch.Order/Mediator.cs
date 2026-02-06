using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.In.GetSamCodeWithBranch.Order.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.In.GetSamCodeWithBranch.Order.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.In.GetSamCodeWithBranch.Order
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

                inputRequest.RequestId = $"{inputRequest.SayadId}-{inputRequest.RequestId}-{DateTime.Now.ToString("yyyyMMddHHmmssfff")}"; 
                dispatcherMessage.BodyBytes = inputRequest.ToSafeJson().ConvertToBytes();                

                var ncList = CreateNCList(inputRequest);
                var outputRequests = OutputRequest.Set(ncList);
                var mappings = CommonHelper.CreateInputOutputMapping(ncList, inputRequest);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.PROXY.SELFCALL", outputRequests.ToSafeJson());
                dispatcherMessage.SetExtraValue("Ex-ChequeIssue-AccessToken", dispatcherMessage.RequestHeaders["accessToken"].First());
                dispatcherMessage.SetExtraValue("Ex-ChequeIssue-InputOutputMappings", mappings);
                dispatcherMessage.SetExtraValue("Ex-ChequeIssue-NCSentToCore", ncList);
                dispatcherMessage.SetExtraValue("SSORequestId", inputRequest.RequestId);
                dispatcherMessage.SetExtraValue("IsPod", inputRequest.IsPod);
                dispatcherMessage.RequestHeaders.Remove("accessToken");            
                dispatcherMessage.ContentType = "application/json";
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

        #region PRIVATE METHODS

        private void ValidateAccessToken(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue("accessToken", out var accessToken) || string.IsNullOrWhiteSpace(accessToken.FirstOrDefault()))
                throw new MediatorException("InvalidInput", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "accessToken", ParamPath = "accessToken" } });
        }

        public static List<string> CreateNCList(InputRequest inputRequest)
        {
            var nationalCodeList = new List<string>();

            nationalCodeList.AddRange(inputRequest.AccountOwnersNationalCode);
            inputRequest.SignersNationalCodelist.ForEach(n =>
            {
                nationalCodeList.Add(n.SignerNationalCode);
                if (!string.IsNullOrWhiteSpace(n.SignGrantorNationalCode))
                    nationalCodeList.Add(n.SignGrantorNationalCode);
            });

            nationalCodeList.Add(inputRequest.SignerNationalCode);

            if (!string.IsNullOrWhiteSpace(inputRequest.SignerOrganizationNationalCode))
                nationalCodeList.Add(inputRequest.SignerOrganizationNationalCode);

            return nationalCodeList.Distinct().ToList();
        }

        #endregion
    }
}