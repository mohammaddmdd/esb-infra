using HeaderHelper = Mediator.Ex.Samat.SendTashilatVariz.Helpers.HeaderHelper;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Samat.SendTashilatVariz.Helpers;
using Mediator.Ex.Samat.SendTashilatVariz.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Samat.SendTashilatVariz.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

//ESBEX-2989
namespace Mediator.Ex.Samat.SendTashilatVariz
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

                CalculateHeader(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("SamatResponseIsEmpty", (int)RsCodeType.UnknownError);

                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>();
                var sendTashilatVarizResult = (response?.Body?.SendTashilatVarizResponse?.SendTashilatVarizResult) ?? throw new MediatorException("SamatResponseIsNull", (int)RsCodeType.UnknownError);

                Result result;
                var rsCode = !sendTashilatVarizResult.HasError.GetValueOrDefault() && sendTashilatVarizResult.ReturnValue.GetValueOrDefault() ? (int)RsCodeType.SuccessResult : (int)RsCodeType.UnknownError;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);

                if (rsCode == (int)RsCodeType.SuccessResult)
                    result = Result.Set(message);
                else
                {
                    var apiVersion = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiVersion).ToSafeInt();
                    var errorList = await GenerateErrorList(dispatcherMessage, message, requestManager, sendTashilatVarizResult, apiVersion);
                    result = Result.Set(message, errorList);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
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
                { MediatorConst.SOAPAction, "http://tempuri.org/ISamatService/SendTashilatVariz" },
                { MediatorConst.Authorization , authBasic}
            };

            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }

        private static List<string> ExtractInputPropertiesV2()
        {
            return new List<string>
            {
                {nameof(InputRequest.ActCode)},
                {nameof(InputRequest.AmBedehiKolBnft)},
                {nameof(InputRequest.AmBedehiKolOrg)},
                {nameof(InputRequest.AmDirkard)},
                {nameof(InputRequest.AmEltezam)},
                {nameof(InputRequest.AmMashkukBnft)},
                {nameof(InputRequest.AmMashkukOrg)},
                {nameof(InputRequest.AmMoavaghBnft)},
                {nameof(InputRequest.AmMoavaghOrg)},
                {nameof(InputRequest.AmSarResidBnft)},
                {nameof(InputRequest.AmSarResidOrg)},
                {nameof(InputRequest.AmSukhtOrg)},
                {nameof(InputRequest.BankCode)},
                {nameof(InputRequest.RequestNum)},
                {nameof(InputRequest.ShobeCode)},
                {nameof(InputRequest.VarizDate)},
            };
        }

        private static List<string> ExtractInputPropertiesV3()
        {
            return new List<string>
            {
                {nameof(InputRequest.ActCode)},
                {nameof(InputRequest.AmBedehiKolBnft)},
                {nameof(InputRequest.AmBedehiKolOrg)},
                {nameof(InputRequest.AmEltezam)},
                {nameof(InputRequest.AmMashkukBnft)},
                {nameof(InputRequest.AmMashkukOrg)},
                {nameof(InputRequest.AmMoavaghBnft)},
                {nameof(InputRequest.AmMoavaghOrg)},
                {nameof(InputRequest.AmSarResidBnft)},
                {nameof(InputRequest.AmSarResidOrg)},
                {nameof(InputRequest.AmSukhtOrg)},
                {nameof(InputRequest.BankCode)},
                {nameof(InputRequest.RequestNum)},
                {nameof(InputRequest.ShobeCode)},
                {nameof(InputRequest.VarizDate)},
                {nameof(InputRequest.AmPeigiri)},
                {nameof(InputRequest.PaidOrgAm)},
                {nameof(InputRequest.PaidBenefitAm)},
                {nameof(InputRequest.GovRemainOrgAm)},
                {nameof(InputRequest.GovRemainBnftAm)},
                {nameof(InputRequest.WatchBnftAm)},
                {nameof(InputRequest.WatchOrgAm)},
                {nameof(InputRequest.NotPaidCount)},
                {nameof(InputRequest.NotPaidAm)},
                {nameof(InputRequest.RemainedCount)},
                {nameof(InputRequest.RemainedAm)},
            };
        }

        private static async Task<List<ErrorItem>> GenerateErrorList(DispatcherMessage dispatcherMessage, Message message, IRequestManager requestManager, SendTashilatVarizResult response, int apiVersion)
        {
            if (response?.Errors?.Error == null || !response.Errors.Error.Any()) return null;

            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = apiVersion == (int)SamatVersion.V3 ? ExtractInputPropertiesV3() : ExtractInputPropertiesV2();
            var duplicatedKeys = dispatcherMessage.ApiOptions[MediatorConst.SamatDuplicatedKeys];
            var duplicatedMappedErrors = duplicatedKeys.Split(",").ToList();

            foreach (var error in response?.Errors?.Error)
            {
                error.ErrorDsc = error.ErrorDsc?.Trim();
                if (duplicatedMappedErrors.Any(e => e.Contains(error.ErrorCd)))
                {
                    var errorCode = duplicatedMappedErrors.FirstOrDefault(e => e.Contains(error.ErrorCd));
                    message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, errorCode.Substring(errorCode.IndexOf(":") + 1));
                    if (!errorResponseList.Any(e => e.Code == message.RsCode))
                        errorResponseList.Add(new ErrorItem
                        {
                            Code = message.RsCode,
                            Desc = message.FaMessage
                        });
                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, error.ErrorCd.ToString());
                    var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.ErrorDsc, StringComparison.OrdinalIgnoreCase) >= 0);
                    var errorItem = new ErrorItem
                    {
                        Desc = error.ErrorDsc,
                        Code = message.RsCode,
                    };

                    if (propPath != null)
                    {
                        errorItem.ParamName = error.ErrorDsc;
                        errorItem.ParamPath = propPath;
                        errorItem.Desc = message.FaMessage;
                    }

                    errorResponseList.Add(errorItem);
                }
            }

            return errorResponseList;
        }

        #endregion
    }
}
