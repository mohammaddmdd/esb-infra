using Polly;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Sahand.Provisioning.Models;
using Mediator.Ex.Sahand.Provisioning.Shared;
using Mediator.Ex.Sahand.Provisioning.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Sahand.Provisioning.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-3531, 3195
namespace Mediator.Ex.Sahand.Provisioning
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                //string cvv2Hex = string.Empty;
                DigitalEnvelope cvv2DigitalEnvelop = null;
                if (!string.IsNullOrWhiteSpace(inputRequest.EncCvv2))
                {
                    cvv2DigitalEnvelop = CommonHelper.DeSerializeByteToObject(Convert.FromBase64String(inputRequest.EncCvv2), logger);

                    if (cvv2DigitalEnvelop is null || string.IsNullOrWhiteSpace(cvv2DigitalEnvelop.EncryptedData))
                        throw new MediatorException("Cvv2DigitalEnvelopDataIsNull", (int)RsCodeType.WrongInputParameters);

                    //cvv2Hex = CommonHelper.ConvertObjectToHex(cvv2DigitalEnvelop, logger);
                }

                //string tokenHex = null;
                DigitalEnvelope tokenDigitalEnvelop = null;
                if (!string.IsNullOrWhiteSpace(inputRequest.EncTokenUniqueReference))
                {
                    tokenDigitalEnvelop = CommonHelper.DeSerializeByteToObject(Convert.FromBase64String(inputRequest.EncTokenUniqueReference), logger);

                    if (tokenDigitalEnvelop is null || string.IsNullOrWhiteSpace(tokenDigitalEnvelop.EncryptedData))
                        throw new MediatorException("TokenDigitalEnvelopDataIsNull", (int)RsCodeType.WrongInputParameters);

                    //tokenHex = CommonHelper.ConvertObjectToHex(tokenDigitalEnvelop, logger);
                }

                var outputRequest = OutputRequest.Create(inputRequest, cvv2DigitalEnvelop, tokenDigitalEnvelop);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = SahandConst.JsonContentType;
                dispatcherMessage.SetExtraValue(SahandConst.Trace, inputRequest.Trace);
                dispatcherMessage.EndPointModel.MethodName = SahandConst.EndPointMethodName;
                CreateHeaderRequest(dispatcherMessage, requestManager);
                dispatcherMessage.EndPointModel.MethodName = string.Empty;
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
                    throw new MediatorException("SahandResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                Response response = null;
                Policy<Response>
                    .Handle<Exception>()
                    .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnSuccessResponse>())
                    .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponse>());

                if (response is null)
                    throw new MediatorException("SahandResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                dispatcherMessage.EndPointResponse = await GenerateEndPointResponse(dispatcherMessage, response, requestManager);
                dispatcherMessage.ContentType = SahandConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Medthods

        private async Task<string> GenerateEndPointResponse(DispatcherMessage dispatcherMessage, Response response, IRequestManager requestManager)
        {
            var endPointResponse = string.Empty;
            List<ErrorItemWithValue> errorItems = null;
            Message message;

            switch (response)
            {
                case SuccessResponse successResponse:
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        var result = SuccessResult.Create(message, successResponse);
                        endPointResponse = result.ToSafeJson();
                    }
                    break;
                case UnSuccessResponse failedResponse:
                    {
                        UnsuccessResult result;
                        var traceCode = dispatcherMessage.GetExtraValue<string>(SahandConst.Trace).ToSafeLong();
                        if (failedResponse.Status.HasValue)
                        {
                            switch (failedResponse.Status)
                            {
                                case (int)SahandStatusType.BusinessException:
                                    {
                                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);
                                        var inputProps = ExtractInputProperties();
                                        errorItems = (await Task.WhenAll(failedResponse.Result.Select(e => ConvertToErrorItem(requestManager, inputProps, e)))).ToList();
                                        result = UnsuccessResult.Create(message, traceCode, errorItems, response);
                                        endPointResponse = result.ToSafeJson();
                                        break;
                                    }
                                case (int)SahandStatusType.AuthenticationException:
                                case (int)SahandStatusType.AuthorizationException:
                                case (int)SahandStatusType.Timeout:
                                case (int)SahandStatusType.InternalServerError:
                                default:
                                    {
                                        message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(SahandConst.SourceName, failedResponse.Result[0].Code.ToSafeString());
                                        result = UnsuccessResult.Create(message, traceCode, errorItems, response);
                                        endPointResponse = result.ToSafeJson();
                                    }
                                    break;
                            }
                        }
                        else
                        {
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);
                            result = UnsuccessResult.Create(message, traceCode, errorItems, response);
                            endPointResponse = result.ToSafeJson();
                        }
                        break;
                    }
                default:
                    {
                        var traceCode = dispatcherMessage.GetExtraValue<string>(SahandConst.Trace).ToSafeLong();
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);

                        var result = UnsuccessResult.Create(message, traceCode, errorItems, response);
                        endPointResponse = result.ToSafeJson();
                    }
                    break;
            }

            return endPointResponse;
        }

        private static Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "trace" , nameof(InputRequest.Trace) },
                        { "tokenRequestorId" , nameof(InputRequest.TokenRequestorId) },
                        { "encCvv2" , nameof(InputRequest.EncCvv2) },
                        { "panUniqueReference" , nameof(InputRequest.PanUniqueReference) },
                        { "termsAndConditionsAcceptance" , nameof(InputRequest.TermsAndConditionsAcceptance) },
                     };
        }

        private static async Task<ErrorItemWithValue> ConvertToErrorItem(IRequestManager requestManager, Dictionary<string, string> props, FailedResponseResult error)
        {
            var errorMessage = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(SahandConst.SourceName, error.Code);

            return new ErrorItemWithValue()
            {
                Code = errorMessage.RsCode,
                Desc = error.Description,
                ParamName = error.Param,
                ParamPath = props.FirstOrDefault(p => p.Key.IndexOf(error.Param, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? error.Param,
                Values = error.Values
            };
        }

        private static void CreateHeaderRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var option = dispatcherMessage.ApiOptions;
            var headerKeyValues = new Dictionary<string, string>
            {
                {SahandConst.Authorization, HeadersHelper.GenerateBasicAuth(option[SahandConst.SharedSecret], option[SahandConst.Username])},
                {SahandConst.Accept, SahandConst.JsonContentType },
                {SahandConst.ContentType, SahandConst.JsonContentType },
            };

            HeadersHelper.AddOrUpdateRange(dispatcherMessage, headerKeyValues);

            requestManager.SetHarimSignature(dispatcherMessage, option[SahandConst.AcquirerPrivateKey], null, new[] { SahandConst.ClientIp, SahandConst.AcceptVersion, SahandConst.Authorization, SahandConst.Host, SahandConst.Signature });
        }

        #endregion
    }
}
