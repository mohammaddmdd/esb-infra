using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Samat.GetEstelamRqNo.Shared;
using Mediator.Ex.Samat.GetEstelamRqNo.Models;
using Mediator.Ex.Samat.GetEstelamRqNo.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Samat.GetEstelamRqNo.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.Samat.GetEstelamRqNo.Helpers.HeadersHelper;

//ESBEX-2991
namespace Mediator.Ex.Samat.GetEstelamRqNo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                CalculateHeader(dispatcherMessage);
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.ModuleSection.Equals(MediatorConst.ModuleName, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("SamatResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                    var isPure = true;
                    if (dispatcherMessage.RequestHeaders.Any(a => a.Key == MediatorConst.IsPure))
                        isPure = dispatcherMessage.RequestHeaders[MediatorConst.IsPure].First().ToSafeBool();

                    IResult result;
                    if (CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiVersion).ToSafeInt() == (int)ApiVersion.V3)
                        result = await GenerateNewVersion(dispatcherMessage, requestManager, isPure);
                    else
                        result = await GenerateOldVersion(dispatcherMessage, requestManager, isPure);


                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    {
                        try
                        {

                            if (CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiVersion).ToSafeInt() == (int)ApiVersion.V3)
                            {
                                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<NewResponse>();

                                if (response?.Body?.GetEstelamRqNoResponse?.GetEstelamRqNoResult is null)
                                    dispatcherMessage.EndPointResponse = GetEstelamRqNoResultNew.Create().ToSafeJson();
                                else
                                    dispatcherMessage.EndPointResponse = GetEstelamRqNoResultNew.Create(response.Body.GetEstelamRqNoResponse.GetEstelamRqNoResult).ToSafeJson();
                            }
                            else
                            {
                                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<OldResponse>();
                                if (response?.Body?.GetEstelamRqNoResponse?.GetEstelamRqNoResult is null)
                                    dispatcherMessage.EndPointResponse = GetEstelamRqNoResultOld.Create().ToSafeJson();
                                else
                                    dispatcherMessage.EndPointResponse = GetEstelamRqNoResultOld.Create(response.Body.GetEstelamRqNoResponse.GetEstelamRqNoResult).ToSafeJson();
                            }
                        }
                        catch (Exception)
                        {
                            if (CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiVersion).ToSafeInt() == (int)ApiVersion.V3)
                                dispatcherMessage.EndPointResponse = GetEstelamRqNoResultNew.Create().ToSafeJson();
                            else
                                dispatcherMessage.EndPointResponse = GetEstelamRqNoResultOld.Create().ToSafeJson();
                        }
                    }
                    else
                    {
                        if (CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiVersion).ToSafeInt() == (int)ApiVersion.V3)
                            dispatcherMessage.EndPointResponse = GetEstelamRqNoResultNew.Create().ToSafeJson();
                        else
                            dispatcherMessage.EndPointResponse = GetEstelamRqNoResultOld.Create().ToSafeJson();
                    }
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods

        private static void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
            var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
            var auth = $"{username}:{password}";
            string authBasic = $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";

            var headers = new Dictionary<string, string>
        {
            { MediatorConst.SOAPAction, MediatorConst.SoapActionValue},
            { MediatorConst.Authorization , authBasic}
        };

            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }

        private static List<string> ExtractInputProperties()
        {
            return new List<string>
            {
                $"{nameof(InputRequest.EstlmId)}",
                $"{nameof(InputRequest.BankCode)}",
                $"{nameof(InputRequest.ShobeCode)}",
                $"{nameof(InputRequest.RequestNum)}"
            };
        }

        private static async Task<List<ErrorItem>> GenerateErrorList(Message message, IRequestManager requestManager, MainErrors errors)
        {
            if (errors?.Error is null || !errors.Error.Any())
                return null;

            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = ExtractInputProperties();

            foreach (var error in errors.Error)
            {
                error.ErrorDsc = error.ErrorDsc?.Trim();
                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, error.ErrorCd.ToSafeString());
                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.ErrorDsc, StringComparison.OrdinalIgnoreCase) >= 0);
                var errorItem = new ErrorItem
                {
                    Desc = error.ErrorDsc,
                    Code = message.RsCode,
                };

                if (propPath != null)
                {
                    if (message.RsCode == (int)RsCodeType.UnknownError && !string.IsNullOrWhiteSpace(error.ErrorDsc))
                        message.FaMessage = error.ErrorDsc;

                    errorItem.ParamName = error.ErrorDsc;
                    errorItem.ParamPath = propPath;
                    errorItem.Desc = message.FaMessage;
                }

                errorResponseList.Add(errorItem);
            }

            return errorResponseList;
        }

        private static async Task<IResult> GenerateNewVersion(DispatcherMessage dispatcherMessage, IRequestManager requestManager, bool isPure)
        {
            var response = await dispatcherMessage.EndPointResponse?.XmlDeserialize<NewResponse>();
            var getEstelamRqNoResponse = (response?.Body?.GetEstelamRqNoResponse?.GetEstelamRqNoResult) ?? throw new MediatorException("SamatResponseIsNull", (int)RsCodeType.InvalidServerResponse);
            IResult result;

            if (isPure)
            {
                if (!dispatcherMessage.StaticValues.TryGetValue(MediatorConst.IsObjectResult, out var isObject))
                    isObject = "false";

                if (getEstelamRqNoResponse?.Errors?.Error != null && getEstelamRqNoResponse.Errors.Error.Count == 1 && isObject.ToSafeBool())
                    result = NewPureObjectResult.Create(getEstelamRqNoResponse);
                else
                    result = NewPureArrayResult.Create(getEstelamRqNoResponse);
            }
            else
            {
                var rsCode = !getEstelamRqNoResponse.HasError.ToSafeBool() ? (int)RsCodeType.SuccessResult : (int)RsCodeType.UnknownError;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);

                if (rsCode == (int)RsCodeType.SuccessResult)
                    result = NewResult.Create(message, getEstelamRqNoResponse.ReturnValue);
                else
                {
                    var errorList = await GenerateErrorList(message, requestManager, getEstelamRqNoResponse.Errors);
                    result = NewResult.Create(message, getEstelamRqNoResponse.ReturnValue, errorList);
                }
            }
            return result;
        }

        private static async Task<IResult> GenerateOldVersion(DispatcherMessage dispatcherMessage, IRequestManager requestManager, bool isPure)
        {
            var response = await dispatcherMessage.EndPointResponse?.XmlDeserialize<OldResponse>();
            var getEstelamRqNoResponse = (response?.Body?.GetEstelamRqNoResponse?.GetEstelamRqNoResult) ?? throw new MediatorException("SamatResponseIsNull", (int)RsCodeType.InvalidServerResponse);

            IResult result;
            if (isPure)
            {
                if (!dispatcherMessage.StaticValues.TryGetValue(MediatorConst.IsObjectResult, out var isObject))
                    isObject = "false";

                if (getEstelamRqNoResponse?.Errors?.Error != null && getEstelamRqNoResponse.Errors.Error.Count == 1 && isObject.ToSafeBool())
                    result = OldPureObjectResult.Create(getEstelamRqNoResponse);
                else
                    result = OldPureArrayResult.Create(getEstelamRqNoResponse);
            }
            else
            {
                var rsCode = !getEstelamRqNoResponse.HasError.ToSafeBool() ? (int)RsCodeType.SuccessResult : (int)RsCodeType.UnknownError;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);

                if (rsCode == (int)RsCodeType.SuccessResult)
                    result = OldResult.Create(message, getEstelamRqNoResponse.ReturnValue);
                else
                {
                    var errorList = await GenerateErrorList(message, requestManager, getEstelamRqNoResponse.Errors);
                    result = OldResult.Create(message, getEstelamRqNoResponse.ReturnValue, errorList);
                }
            }
            return result;
        }

        #endregion
    }
}