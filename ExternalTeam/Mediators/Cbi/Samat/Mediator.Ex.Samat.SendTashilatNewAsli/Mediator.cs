using HeaderHelper = Mediator.Ex.Samat.SendTashilatNewAsli.Helpers.HeadersHelper;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Samat.SendTashilatNewAsli.Helpers;
using Mediator.Ex.Samat.SendTashilatNewAsli.Models;
using Mediator.Ex.Samat.SendTashilatNewAsli.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

//ESBEX-3052
//ESBEX-2987
namespace Mediator.Ex.Samat.SendTashilatNewAsli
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
                logger.LogInformation($"ReqToSamat:{outputRequest}");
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
                IResult result;
                Message message;
                Response response;
                SendTashilatNewAsliResult sendTashilatNewAsliResult;

                if (dispatcherMessage.ModuleSection.Equals(MediatorConst.Samat, StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        response = await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>();
                        sendTashilatNewAsliResult = response?.Body?.SendTashilatNewAsliResponse?.SendTashilatNewAsliResult;
                        result = SamatResult.Set(sendTashilatNewAsliResult);
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }
                    catch (Exception)
                    {
                        dispatcherMessage.EndPointResponse = new SamatResult().ToSafeJson();
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("SamatResponseIsEmpty", (int)RsCodeType.UnknownError);                   

                    response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>();
                    sendTashilatNewAsliResult = response?.Body?.SendTashilatNewAsliResponse?.SendTashilatNewAsliResult ?? throw new MediatorException("SamatResponseIsNull", (int)RsCodeType.UnknownError);

                    var rsCode = !sendTashilatNewAsliResult.HasError.GetValueOrDefault(true) && sendTashilatNewAsliResult.ReturnValue.GetValueOrDefault(false) ? (int)RsCodeType.SuccessResult : (int)RsCodeType.UnknownError;
                    message = await requestManager.GetResultMessageByRsCode(rsCode);

                    if (rsCode == (int)RsCodeType.SuccessResult)
                        result = EsbResult.Set(message);
                    else
                    {
                        var apiVersion = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiVersion).ToSafeInt();
                        var errorList = await GenerateErrorList(message, requestManager, sendTashilatNewAsliResult, apiVersion);

                        var providerError = GetProviderErrorHeaderValue(dispatcherMessage);
                        if (providerError)
                        {
                            result = EsbPureResult.Set(sendTashilatNewAsliResult, message, errorList);
                        }
                        else
                        {
                            result = EsbResult.Set(message, errorList);
                        }
                    }

                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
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
                { MediatorConst.SOAPAction, "http://tempuri.org/ISamatService/SendTashilatNewAsli" },
                { MediatorConst.Authorization , authBasic }
            };

            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }

        private static List<string> ExtractInputPropertiesV2()
        {
            return new List<string>
            {
                { nameof(InputRequest.RequestNum) },
                { nameof(InputRequest.GhrDate) },
                { nameof(InputRequest.LastMatDate) },
                { nameof(InputRequest.FirstMatDate) },
                { nameof(InputRequest.ArzCode) },
                { nameof(InputRequest.BankThdAm) },
                { nameof(InputRequest.ArzTasType) },
                { nameof(InputRequest.ArzRate) },
                { nameof(InputRequest.OriginalAm) },
                { nameof(InputRequest.BenefitAm) },
                { nameof(InputRequest.BenefitRate) },
                { nameof(InputRequest.GovermentAm) },
                { nameof(InputRequest.GhrType) },
                { nameof(InputRequest.EstemhalType) },
                { nameof(InputRequest.EstemhalDate) }
            };
        }

        private static List<string> ExtractInputPropertiesV3()
        {
            return new List<string>
            {
                { nameof(InputRequest.RequestNum) },
                { nameof(InputRequest.GhrDate) },
                { nameof(InputRequest.LastMatDate) },
                { nameof(InputRequest.FirstMatDate) },
                { nameof(InputRequest.ArzCode) },
                { nameof(InputRequest.BankThdAm) },
                { nameof(InputRequest.ArzTasType) },
                { nameof(InputRequest.FeeAmount) },
                { nameof(InputRequest.BenefitAm) },
                { nameof(InputRequest.BenefitRate) },
                { nameof(InputRequest.GovBenefitAm) },
                { nameof(InputRequest.GovOriginalAm) }
            };
        }

        private static async Task<List<ErrorItem>> GenerateErrorList(Message message, IRequestManager requestManager, SendTashilatNewAsliResult response, int apiVersion)
        {
            if (response?.Errors?.Error == null || !response.Errors.Error.Any()) return null;

            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = apiVersion == (int)SamatVersion.V3 ? ExtractInputPropertiesV3() : ExtractInputPropertiesV2();

            foreach (var error in response.Errors.Error)
            {
                error.ErrorDsc = error.ErrorDsc?.Trim();
                message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, error.ErrorCd.ToSafeString());
                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.ErrorDsc, StringComparison.OrdinalIgnoreCase) >= 0);
                var errorItem = new ErrorItem
                {
                    Desc = message.FaMessage,
                    Code = message.RsCode,
                };

                if (propPath != null)
                {
                    errorItem.ParamName = error.ErrorDsc;
                    errorItem.ParamPath = propPath;
                }
                errorResponseList.Add(errorItem);
            }

            return errorResponseList;
        }
        private static bool GetProviderErrorHeaderValue(DispatcherMessage dispatcherMessage)
        {
            var providerError = false;
            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == MediatorConst.ProviderError))
                providerError = dispatcherMessage.RequestHeaders[MediatorConst.ProviderError].First().ToSafeBool();
            return providerError;
        }
        #endregion
    }
}
