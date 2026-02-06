using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mediator.Dgt.PodDgt.GetShebaInfo.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Dgt.PodDgt.GetShebaInfo.Shared;
using HeaderHelper = Mediator.Dgt.PodDgt.GetShebaInfo.Helpers.HeaderHelper;
using System.Linq;
using Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels;
using Mediator.Dgt.PodDgt.GetShebaInfo.Helpers;

namespace Mediator.Dgt.PodDgt.GetShebaInfo
{
    /// <summary>
    /// استعلام شبا پادی
    /// ESBDGT-618
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var reuestBody = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");

                if (string.IsNullOrEmpty(reuestBody))
                {
                    reuestBody = dispatcherMessage.BodyBytes.ConvertToString();
                    SetExtraInfo($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage, reuestBody);
                }

                var inputRequest = reuestBody.JsonDeserialize<InputRequest>();

                var requestHeaders = new Dictionary<string, string>
                    {
                        { ConstVariables.KeyToken, dispatcherMessage.ApiOptions[ConstVariables.ValueToken] },
                        { ConstVariables.KeyTokenIssuer , dispatcherMessage.StaticValues[ConstVariables.ValueTokenIssuer] }
                    };

                HeaderHelper.AddOrUpdateRange(dispatcherMessage, requestHeaders);

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Set(inputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("PodDgtGetShebaInfoResponseIsNull", 0);

                string completedResult = string.Empty;
                var successfullErrorCodes = dispatcherMessage.StaticValues[ConstVariables.ErrorCodesMakeShebaResponseTrue].ToSafeString().SplitString(",").ToList();
                var shebaNotFoundCodes = dispatcherMessage.StaticValues[ConstVariables.ErrorCodesOfShebaNotFound].ToSafeString().SplitString(",").ToList();

                var message = !response.HasError.GetValueOrDefault(true) || (response.HasError.GetValueOrDefault(true) && successfullErrorCodes.Contains(response.ErrorCode))
                    ? await requestManager.GetResultMessageByRsCode((int)ResultCodeTypes.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages("PodIpg", response?.ErrorCode);

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                if (!response.HasError.GetValueOrDefault(true) || (response.HasError.GetValueOrDefault(true) && !successfullErrorCodes.Contains(response.ErrorCode)))
                    //Real success with Sheba detail from pod
                    response.Result.AccountStatus = HelperShebaDetailMapper.MapStatus(response, successfullErrorCodes);
                else
                {
                    //Only Sheba Not Found--> Set ResultModel From InputRequest.
                    var inputRequest = GetExtraInfo(dispatcherMessage, $"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");
                    var fakeSheba = CreateFakeShebaDetail(inputRequest, response);
                    fakeSheba.AccountStatus = HelperShebaDetailMapper.MapStatus(response, successfullErrorCodes);
                    fakeSheba.AccountStatusCode = HelperShebaDetailMapper.MapStatusCode(response, successfullErrorCodes);
                    response.Result = fakeSheba;
                }
                completedResult = Result.Set(message, response).ToJson();
                SetExtraInfo($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage, completedResult);
                dispatcherMessage.EndPointResponse = completedResult;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        
        #region PrivateMethods

        private void SetExtraInfo(string ExtraKeyName, DispatcherMessage dispatcherMessage, string data)
        {
            dispatcherMessage.SetExtraValue(ExtraKeyName, data);
        }

        private InputRequest GetExtraInfo(DispatcherMessage dispatcherMessage, string ExtraKeyName)
        {
            return dispatcherMessage.GetExtraValue<string>(ExtraKeyName).JsonDeserialize<InputRequest>();
        }

        private ResponseShebaInfo CreateFakeShebaDetail(InputRequest inputRequest, Response response)
        {
            var fakeShebaData = new ResponseShebaInfo()
            {
                RequestedIban = inputRequest?.Sheba,
                AccountStatus = response?.Result?.AccountStatus,
                AccountStatusCode = response?.Result?.AccountStatusCode,
                AccountNumber = response?.Result?.AccountNumber,
                AccountName = response?.Result?.AccountName,
                ReferenceNumber = response?.Result?.ReferenceNumber,
                PaymentCode = response?.Result?.PaymentCode,
                AccountComment = response?.Result?.AccountComment,
                PaymentCodeValid = response?.Result?.PaymentCodeValid,
                AccountOwners = response?.Result?.AccountOwners
            };
            return fakeShebaData;
        }

        #endregion

        #region TestData Do Not Delete 
        //Error Response From Live
        //dispatcherMessage.EndPointResponse = "{ 'hasError':true,'messageId':0,'referenceNumber':'3031127899','errorCode':284999,'message':'client not authenticated. 0 - null','count':0}";

        //Error Response From Test
        //dispatcherMessage.EndPointResponse = "{'hasError':true,'messageId':0,'referenceNumber':'3011654741','errorCode': 4,'count':0,'ott':'cd688b100d5ef091','message':'اجازه دسترسی به این سرویس را ندارید'}";

        //Error Response From Test
        //dispatcherMessage.EndPointResponse = "{'hasError':true,'messageId':0,'referenceNumber':'3011654741','errorCode': 999,'count':0,'ott':'cd688b100d5ef091','message':'اجازه دسترسی به این سرویس را ندارید'}";

        //Success Response From Live
        //dispatcherMessage.EndPointResponse = "{'hasError':false,'messageId':0,'referenceNumber':'3011654740','errorCode':0,'count':0,'ott':'cd688b100d5ef090','result':{'requestedIban':'IR860570077700000018170001','accountNumber':'10488396.4209654','accountStatus':'حساب فعال است','accountStatusCode':'ACCOUNT_ACTIVE','accountName':'حساب user-15884148829882','accountOwners':[{'firstName':'محمدامین','lastName':'پاکروان'}]}}";

        //Success Response From Live
        //dispatcherMessage.EndPointResponse = "{'hasError':true,'messageId':0,'referenceNumber':'3011654740','errorCode':226,'count':0,'ott':'cd688b100d5ef090','result':{'requestedIban':'IR860570077700000018170001','accountNumber':'10488396.4209654','accountStatus':'حساب فعال است','accountStatusCode':'ACCOUNT_ACTIVE','accountName':'حساب user-15884148829882','accountOwners':[{'firstName':'محمدامین','lastName':'پاکروان'}]}}";
        #endregion
    }
}
