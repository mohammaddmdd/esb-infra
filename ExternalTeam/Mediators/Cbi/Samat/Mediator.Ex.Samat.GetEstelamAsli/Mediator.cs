using HeaderHelper = Mediator.Ex.Samat.GetEstelamAsli.Helpers.HeaderHelper;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Samat.GetEstelamAsli.Helpers;
using Mediator.Ex.Samat.GetEstelamAsli.Shared;
using Mediator.Ex.Samat.GetEstelamAsli.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

//ESBEX-2990
//ESBEX-3050
namespace Mediator.Ex.Samat.GetEstelamAsli
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                InputRequest inputRequest = null;
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                if (!string.IsNullOrWhiteSpace(body))
                    inputRequest = body.JsonDeserialize<InputRequest>();

                var apiVersion = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiVersion).ToSafeInt();
                var outputRequest = apiVersion == (int)SamatVersion.V3 ? OutputRequest.CreateV3(body, inputRequest) : OutputRequest.CreateV2(body, inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.XmlContent;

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
                IResult result;
                if (dispatcherMessage.ModuleSection.Equals(MediatorConst.ExSamatModule, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("SamatResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                    var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>();
                    var getEstelamAsli = (response?.Body?.GetEstelamAsliResponse?.GetEstelamAsliResult) ?? throw new MediatorException("SamatResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                    var apiVersion = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiVersion).ToSafeInt();
                    var isPure = true;
                    if (dispatcherMessage.RequestHeaders.Any(a => a.Key == MediatorConst.IsPure))
                        isPure = dispatcherMessage.RequestHeaders[MediatorConst.IsPure].First().ToSafeBool();

                    if (isPure)
                    {
                        if (!dispatcherMessage.StaticValues.TryGetValue(MediatorConst.IsObjectResult, out var isObject))
                            isObject = "false";

                        if (getEstelamAsli.Errors?.Error != null && getEstelamAsli.Errors.Error.Count == 1 && isObject.ToSafeBool())
                            result = apiVersion == (int)SamatVersion.V3 ? PureObjectResult.SetNewVersion(getEstelamAsli) : PureObjectResult.Set(getEstelamAsli);
                        else
                            result = apiVersion == (int)SamatVersion.V3 ? PureArrayResult.SetNewVersion(getEstelamAsli) : PureArrayResult.Set(getEstelamAsli);
                    }
                    else
                    {
                        Message message;
                        var rsCode = !getEstelamAsli.HasError.ToSafeBool() ? (int)RsCodeType.SuccessResult : (int)RsCodeType.UnknownError;
                        message = await requestManager.GetResultMessageByRsCode(rsCode);

                        if (rsCode == (int)RsCodeType.SuccessResult)
                            result = apiVersion == (int)SamatVersion.V3 ? Result.SetNewVersion(message, getEstelamAsli.ReturnValue) : Result.Set(message, getEstelamAsli.ReturnValue);
                        else
                        {
                            var errorList = await GenerateErrorList(message, requestManager, getEstelamAsli, apiVersion);
                            result = apiVersion == (int)SamatVersion.V3 ? Result.SetNewVersion(message, getEstelamAsli.ReturnValue, errorList) : Result.Set(message, getEstelamAsli.ReturnValue, errorList);
                        }
                    }
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                {
                    try
                    {
                        var estelamAsliResponse = (await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>())?.Body?.GetEstelamAsliResponse?.GetEstelamAsliResult;

                        if (estelamAsliResponse is null)
                            result = new PureErrorObjectResult();
                        else
                        {
                            if (!dispatcherMessage.StaticValues.TryGetValue(MediatorConst.IsObjectResult, out var isObject))
                                isObject = "false";

                            var apiVersion = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiVersion).ToSafeInt();
                            if (estelamAsliResponse.Errors?.Error != null && estelamAsliResponse.Errors.Error.Count == 1 && isObject.ToSafeBool())
                                result = apiVersion == (int)SamatVersion.V3 ? PureObjectResult.SetNewVersion(estelamAsliResponse) : PureObjectResult.Set(estelamAsliResponse);
                            else
                                result = apiVersion == (int)SamatVersion.V3 ? PureArrayResult.SetNewVersion(estelamAsliResponse) : PureArrayResult.Set(estelamAsliResponse);
                        }
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }
                    catch
                    {
                        dispatcherMessage.EndPointResponse = new PureErrorObjectResult().ToSafeJson();
                    }
                }

                dispatcherMessage.ContentType = MediatorConst.ContentType;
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
                { MediatorConst.SOAPAction, "http://tempuri.org/ISamatService/GetEstelamAsli" },
                { MediatorConst.Authorization ,authBasic }
            };

            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }

        private static List<string> ExtractInputPropertiesV2()
        {
            return new List<string>
            {
                $"{nameof(InputRequest.EstlmId)}",
                $"{nameof(InputRequest.CstmrType)}",
                $"{nameof(InputRequest.CstmrShenase)}",
                $"{nameof(InputRequest.CstmrName)}",
                $"{nameof(InputRequest.CstmrLName)}"
            };
        }

        private static List<string> ExtractInputPropertiesV3()
        {
            return new List<string>
            {
                $"{nameof(InputRequest.EstlmId)}",
                $"{nameof(InputRequest.CstmrType)}",
                $"{nameof(InputRequest.CstmrShenase)}"
            };
        }

        private static async Task<List<ErrorItem>> GenerateErrorList(Message message, IRequestManager requestManager, GetEstelamAsliResultResponse response, int apiVersion)
        {
            if (response.Errors?.Error is null || !response.Errors.Error.Any())
                return null;

            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = apiVersion == (int)SamatVersion.V3 ? ExtractInputPropertiesV3() : ExtractInputPropertiesV2();

            foreach (var error in response.Errors?.Error)
            {
                error.ErrorDsc = error.ErrorDsc?.Trim();
                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SamatModule, error.ErrorCd.ToSafeString());
                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.ErrorDsc, StringComparison.OrdinalIgnoreCase) >= 0);
                var errorItem = new ErrorItem
                {
                    Desc = error.ErrorDsc,
                    Code = message.RsCode,
                };

                if (propPath != null)
                {
                    if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(error.ErrorDsc))
                        message.FaMessage = error.ErrorDsc;

                    errorItem.ParamName = error.ErrorDsc;
                    errorItem.ParamPath = propPath;
                    errorItem.Desc = message.FaMessage;
                }

                errorResponseList.Add(errorItem);
            }

            return errorResponseList;
        }

        #endregion
    }
}