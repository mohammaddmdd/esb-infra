using Mediator.SabteAhval.InquiryPersonByNidBirthDate.Helpers;
using Mediator.SabteAhval.InquiryPersonByNidBirthDate.Shared;
using Mediator.SabteAhval.InquiryPersonByNidBirthDate.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Linq;
using System;

//ESBEX-2855
namespace Mediator.SabteAhval.InquiryPersonByNidBirthDate
{
    public class Mediator : IMediator
    {
        
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($@"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var requestModel = body.JsonDeserialize<RequestModel>();

                if (IsBadRequest(requestModel, out long nId))
                    throw new MediatorException("اطلاعات ورودي اشتباه مي باشد.", 1038);

                var apiOptions = dispatcherMessage.ApiOptions;
                var apiUsername = apiOptions[MediatorConst.ApiUserName];
                var apiPassword = apiOptions[MediatorConst.ApiPassword];
                var keyhanUserId = apiOptions[MediatorConst.KeyhanUserId];
                var keyhanSerialKey = apiOptions[MediatorConst.KeyhanSerialKey];

                string requestXml = OutputRequest.Create(apiUsername, apiPassword, keyhanUserId, keyhanSerialKey, requestModel, nId);

                if (!dispatcherMessage.RequestHeaders.ContainsKey(MediatorConst.SoapAction))
                    dispatcherMessage.RequestHeaders.Add(MediatorConst.SoapAction, new[] { $"{MediatorConst.SoapActionUrl}" });
                else
                    dispatcherMessage.RequestHeaders[MediatorConst.SoapAction] = new[] { $"{MediatorConst.SoapActionUrl}" }; 

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestXml);
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
                
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();

                if (string.IsNullOrWhiteSpace(response.Body.getEstelam4Response.@return.message))
                {
                    if (!dispatcherMessage.ApiOptions["BankName"].Equals("tourism", StringComparison.OrdinalIgnoreCase))
                        dispatcherMessage.EndPointResponse = SuccessResultModel.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult), response).ToJson();
                    else
                        dispatcherMessage.EndPointResponse = SuccessResultModel.SetTourism(await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult), response).ToJson();
                }
                else if (response.Body.getEstelam4Response.@return.message.ToUpper() == "IS_EXCEPTED")
                {
                    var exceptionObject = response?.Body?.getEstelam4Response?.@return?.exceptionMessage?.JsonDeserialize<ExceptionMessage>();
                    var innerObject = exceptionObject?.Exceptions as JObject;
                    var objectProperty = innerObject?.Properties().ToList().FirstOrDefault();

                    if (!dispatcherMessage.ApiOptions["BankName"].Equals("tourism", StringComparison.OrdinalIgnoreCase))

                        dispatcherMessage.EndPointResponse = SuccessResultModel
                        .SetWithException(await requestManager.GetResultMessageByRsCode(MapExceptionTypeToEsb(objectProperty?.Name)), response, exceptionObject?.Exceptions ?? string.Empty)
                        .ToJson();
                    else
                        dispatcherMessage.EndPointResponse = SuccessResultModel
                        .SetTourismWithException(await requestManager.GetResultMessageByRsCode(MapExceptionTypeToEsb(objectProperty?.Name)), response, exceptionObject?.Exceptions ?? string.Empty)
                        .ToJson();
                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessages("SabteAhval", response.Body.getEstelam4Response.@return.message);

                    if (!dispatcherMessage.ApiOptions["BankName"].Equals("tourism", StringComparison.OrdinalIgnoreCase))
                        dispatcherMessage.EndPointResponse = message.RsCode == (int)RsCodeTypes.SuccessResult ?
                                                            SuccessResultModel.Set(message, response).ToJson() :
                                                            FailedResultModel.Set(message).ToJson();
                    else
                        dispatcherMessage.EndPointResponse = message.RsCode == (int)RsCodeTypes.SuccessResult ?
                                                            SuccessResultModel.SetTourism(message, response).ToJson() :
                                                            FailedResultModel.Set(message).ToJson();
                }
                dispatcherMessage.SetExtraValue($@"RESPONSE-{dispatcherMessage.GetMediatorName()}",dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }


        #region PrivateMethod

        private int MapExceptionTypeToEsb(string exceptionType)
        {
            switch (exceptionType.ToLower())
            {
                case "martyr":
                    return 2313;
                case "suspended":
                case "marked":
                    return 2312;
                case "cancellation":
                    return 1676;
                case "issue":
                    return 2314;
                default:
                    return 1;

            }
        }

        private bool IsBadRequest(RequestModel model, out long nid)
        {
            bool flag = false;
            nid = model.NationalId.ToSafeLong();
            if (model.BirthDate.Length != 8)
                flag = true;
            else if (model.NationalId.Length != 10)
                flag = true;
            else if (nid == 0)
                flag = true;
            else if (!model.BirthDate.IsPersianDateValid())
                flag = true;

            return flag;
        }


        #endregion
    }
}
