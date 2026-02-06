using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Shaparak.CardHolderNumberVerification.Shared;
using Mediator.Ex.Shaparak.CardHolderNumberVerification.Models;
using Mediator.Ex.Shaparak.CardHolderNumberVerification.Helpers;

namespace Mediator.Ex.Shaparak.CardHolderNumberVerification
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var SecurityType = dispatcherMessage.ApiOptions[CardHolderNumberVerificationConst.SecurityType].ToSafeInt();
               
                if (SecurityType != 0)
                {
                    var privateKey = CommonHelper.GetConfig(dispatcherMessage, CardHolderNumberVerificationConst.PrivateKey);
                    dispatcherMessage.SecondaryBodyBytes = OutputRequest.Create(inputRequest, SecurityType, privateKey, logger).ToSafeJson().ConvertToBytes();
                }
                else
                    dispatcherMessage.SecondaryBodyBytes = OutputRequest.Create(inputRequest, SecurityType).ToSafeJson().ConvertToBytes();


                var authHeader = $"{dispatcherMessage.ApiOptions[CardHolderNumberVerificationConst.Username]}:{ dispatcherMessage.ApiOptions[CardHolderNumberVerificationConst.Password]}";
                HeadersHelper.AddHeaders(dispatcherMessage, authHeader);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;                 
                dispatcherMessage.ContentType = CardHolderNumberVerificationConst.JsonContentType;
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {               
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("ResponseNull", (int)ResultCodeType.OperationFailedProblem);

                var rsCode = response.Status == (int)ResultCodeType.SuccessResult
                    ? (int)ResultCodeType.SuccessResult
                    : (int)ResultCodeType.NotValidData;

                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                var errorList = await GenerateErrorList(response, requestManager);

                dispatcherMessage.EndPointResponse = Result.Create(response, message, errorList).ToSafeJson();
                dispatcherMessage.ContentType = CardHolderNumberVerificationConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private async Task<List<ErrorItemWithValue>> GenerateErrorList(Response response, IRequestManager requestManager)
        {
            var errorList = new List<ErrorItemWithValue>();

            if (response.Errors == null)
                return null;

            foreach (var error in response.Errors)
            {
                var errorrMessage = await requestManager.GetThirdPartyResultMessages(CardHolderNumberVerificationConst.SourceName, error.ErrorCode.ToString());
                errorList.Add(new ErrorItemWithValue
                {
                    Code = errorrMessage.RsCode,
                    Desc = errorrMessage.FaMessage,
                    ParamName = error.ReferenceName,
                    ParamPath = error.ReferenceName,
                    Values = new List<object>() { error.ExtraData }
                }); ;
            }
            return errorList;
        }

        #endregion
    }
}
