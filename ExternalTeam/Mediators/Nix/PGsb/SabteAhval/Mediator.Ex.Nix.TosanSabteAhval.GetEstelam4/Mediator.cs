using Mediator.Ex.Nix.TosanSabteAhval.GetEstelam4.Helpers;
using Mediator.Ex.Nix.TosanSabteAhval.GetEstelam4.Shared;
using Mediator.Ex.Nix.TosanSabteAhval.GetEstelam4.Models;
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
using System.Linq;
using System;

//ESBEX-3233
namespace Mediator.Ex.Nix.TosanSabteAhval.GetEstelam4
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

                var inputRequest = body.JsonDeserialize<InputRequest>();

                if (IsBadRequest(inputRequest, out long nId))
                    throw new MediatorException("اطلاعات ورودي اشتباه مي باشد.", (int)RsCodeTypes.WrongInputParameters);

                var apiUsername = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.ApiUserName);
                var apiPassword = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.ApiPassword);
                var keyhanUserId = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.KeyhanUserId);
                var keyhanSerialKey = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.KeyhanSerialId);

                string outputRequest = OutputRequest.Create(apiUsername, apiPassword, keyhanUserId, keyhanSerialKey, inputRequest, nId);

                CalculateHeaders(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
            }
            catch (MediatorException)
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeTypes.InvalidServerResponse);

                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                if (string.IsNullOrWhiteSpace(response.Body.getEstelam4Response.@return.message))
                {
                    if (!dispatcherMessage.ApiOptions["BankName"].Equals("tourism", StringComparison.OrdinalIgnoreCase))
                        dispatcherMessage.EndPointResponse = SuccessResultModel.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult), response).ToJson();
                    else
                        dispatcherMessage.EndPointResponse = SuccessResultModel.SetTourism(await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult), response).ToJson();
                }
                else if (response.Body.getEstelam4Response.@return.message.ToUpper() == MediatorConst.IsExcepted)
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
                    var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Body.getEstelam4Response.@return.message);

                    if (!dispatcherMessage.ApiOptions["BankName"].Equals("tourism", StringComparison.OrdinalIgnoreCase))
                        dispatcherMessage.EndPointResponse = message.RsCode == (int)RsCodeTypes.SuccessResult ?
                                                            SuccessResultModel.Set(message, response).ToJson() :
                                                            FailedResultModel.Set(message).ToJson();
                    else
                        dispatcherMessage.EndPointResponse = message.RsCode == (int)RsCodeTypes.SuccessResult ?
                                                            SuccessResultModel.SetTourism(message, response).ToJson() :
                                                            FailedResultModel.Set(message).ToJson();
                }

                dispatcherMessage.SetExtraValue($@"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = MediatorConst.ContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        #region PrivateMethod

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage)
        {
            var headersKeyValues = new Dictionary<string, string>
            {
                { MediatorConst.SoapAction, MediatorConst.SoapActionUrl},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }

        private static int MapExceptionTypeToEsb(string exceptionType)
        {
            return exceptionType.ToLower() switch
            {
                "martyr" => 2313,
                "suspended" or "marked" => 2312,
                "cancellation" => 1676,
                "issue" => 2314,
                _ => 1,
            };
        }

        private static bool IsBadRequest(InputRequest inputRequest, out long nid)
        {
            bool flag = false;
            nid = inputRequest.NationalId.ToSafeLong();
            if (inputRequest.BirthDate.Length != 8)
                flag = true;
            else if (inputRequest.NationalId.Length != 10)
                flag = true;
            else if (nid == 0)
                flag = true;
            else if (!inputRequest.BirthDate.IsPersianDateValid())
                flag = true;

            return flag;
        }

        #endregion
    }
}
