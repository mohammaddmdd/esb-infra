using HeaderHelper = Mediator.Ex.Samat.SendTashilatNewTakmili.Helpers.HeaderHelper;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Samat.SendTashilatNewTakmili.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Samat.SendTashilatNewTakmili.Models;
using Mediator.Ex.Samat.SendTashilatNewTakmili.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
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

//ESBEX-2988
//ESBEX-3048
namespace Mediator.Ex.Samat.SendTashilatNewTakmili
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
                Response response;
                SendTashilatNewTakmiliResult sendTashilatNewTakmiliResult;

                if (dispatcherMessage.ModuleSection.Equals(MediatorConst.Samat, StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        response = await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>();
                        sendTashilatNewTakmiliResult = response?.Body?.SendTashilatNewTakmiliResponse?.SendTashilatNewTakmiliResult;
                        result = SamatResult.Set(sendTashilatNewTakmiliResult);
                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }
                    catch (Exception)
                    {
                        dispatcherMessage.EndPointResponse = new SamatResult().ToSafeJson();
                    }
                }
                else
                {
                    var isPure = true;
                    if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                        isPure = dispatcherMessage.RequestHeaders["IsPure"].First().ToSafeBool();

                    response = await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>();
                    sendTashilatNewTakmiliResult = response?.Body?.SendTashilatNewTakmiliResponse?.SendTashilatNewTakmiliResult ?? throw new MediatorException("SamatResponseIsNull", (int)RsCodeType.UnknownError);

                    var rsCode = !sendTashilatNewTakmiliResult.HasError.GetValueOrDefault(true) && sendTashilatNewTakmiliResult.ReturnValue.GetValueOrDefault(false) ? (int)RsCodeType.SuccessResult : (int)RsCodeType.UnknownError;
                    var message = await requestManager.GetResultMessageByRsCode(rsCode);

                    if (rsCode == (int)RsCodeType.SuccessResult)
                        result = Result.Set(message);
                    else
                    {
                        var apiVersion = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ApiVersion).ToSafeInt();
                        var errorList = await GenerateErrorList(message, requestManager, sendTashilatNewTakmiliResult, apiVersion);

                        if (isPure)
                        {
                            result = PureResult.Set(sendTashilatNewTakmiliResult, message, errorList);
                        }
                        else
                        {
                            result = Result.Set(message, errorList);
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
                { MediatorConst.SOAPAction, "http://tempuri.org/ISamatService/SendTashilatNewTakmili" },
                { MediatorConst.Authorization, authBasic}
            };

            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }

        private static List<string> ExtractInputPropertiesV2()
        {
            return new List<string>
            {
                {nameof(InputRequest.BankPrcnt) },
                {nameof(InputRequest.BoodjeBand) },
                {nameof(InputRequest.BoodjeTbsr) },
                {nameof(InputRequest.BoodjeYear) },
                {nameof(InputRequest.ConsumeLocCd) },
                {nameof(InputRequest.EconomicDtl) },
                {nameof(InputRequest.EconomicPrt) },
                {nameof(InputRequest.PersonCount) },
                {nameof(InputRequest.ProgramMade) },
                {nameof(InputRequest.ProgramNo) },
                {nameof(InputRequest.QestCount) },
                {nameof(InputRequest.OwnerType) },
                {nameof(InputRequest.ReceiveGole) },
                {nameof(InputRequest.RequestNum) },
                {nameof(InputRequest.TafkikTas) },
                {nameof(InputRequest.TarhType) },
                {nameof(InputRequest.TasResource) },
                {nameof(InputRequest.UseType) },
            };
        }

        private static List<string> ExtractInputPropertiesV3()
        {
            return new List<string>
            {
                {nameof(InputRequest.BankPrcnt) },
                {nameof(InputRequest.BoodjeBand) },
                {nameof(InputRequest.BoodjeTbsr) },
                {nameof(InputRequest.BoodjeYear) },
                {nameof(InputRequest.ConsumeLocCd) },
                {nameof(InputRequest.EconomicDtl) },
                {nameof(InputRequest.EconomicPrt) },
                {nameof(InputRequest.PersonCount) },
                {nameof(InputRequest.ProgramMade) },
                {nameof(InputRequest.ProgramNo) },
                {nameof(InputRequest.OwnerType) },
                {nameof(InputRequest.RequestNum) },
                {nameof(InputRequest.TarhType) },
                {nameof(InputRequest.TasResource) },
                {nameof(InputRequest.UseType) },
            };
        }

        private static async Task<List<ErrorItem>> GenerateErrorList(Message message, IRequestManager requestManager, SendTashilatNewTakmiliResult response, int apiVersion)
        {
            if (response?.Errors?.Error == null || !response.Errors.Error.Any()) return null;

            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = apiVersion == (int)SamatVersion.V3 ? ExtractInputPropertiesV3() : ExtractInputPropertiesV2();

            foreach (var error in response.Errors.Error)
            {
                error.ErrorDsc = error.ErrorDsc?.Trim();
                message = await requestManager.GetThirdPartyResultMessages(MediatorConst.Samat, error.ErrorCd.ToSafeString());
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

        #endregion
    }
}
