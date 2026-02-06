using Polly;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sahand.DeliverActivationCode.Shares;
using Mediator.Ex.Sahand.DeliverActivationCode.Models;
using Mediator.Ex.Sahand.DeliverActivationCode.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sahand.DeliverActivationCode.Models.SubModels;

//ESBEX-2670
namespace Mediator.Ex.Sahand.DeliverActivationCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var encryptedActivationMethod = CommonHelper.DeSerializeByteToObject(Convert.FromBase64String(inputRequest.EncActivationCode), logger);

                if (encryptedActivationMethod is null || string.IsNullOrWhiteSpace(encryptedActivationMethod.EncryptedData))
                    throw new MediatorException("EncryptedDataIsNull", (int)RsCodeType.WrongInputParameters);

                var outputRequest = OutputRequest.Set(inputRequest, encryptedActivationMethod);

                dispatcherMessage.SetExtraValue(MediatorConst.TraceCode, inputRequest.Trace);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                dispatcherMessage.EndPointModel.MethodName = MediatorConst.MethodName;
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

                Message message;
                List<ErrorItemWithValue> errorItems = null;
                SahandResponse response = null;
                Policy<SahandResponse>
                    .Handle<Exception>()
                    .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SahandFailedResponse>())
                    .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SahandSuccessResponse>());

                if (response is null)
                    throw new MediatorException("SahandResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                switch (response)
                {
                    case SahandSuccessResponse successResponse:
                        {
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                            var result = SuccessResult.Create(message, successResponse);
                            dispatcherMessage.EndPointResponse = result.ToSafeJson();
                        }
                        break;
                    case SahandFailedResponse failedResponse:
                        {
                            UnsuccessResult result;
                            var traceCode = dispatcherMessage.GetExtraValue<string>(MediatorConst.TraceCode).ToSafeLong();
                            if (failedResponse.Status.HasValue)
                            {
                                switch (failedResponse.Status)
                                {
                                    case (int)SahandStatus.Business:
                                        {
                                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);
                                            var inputProps = ExtractInputProperties();
                                            errorItems = (await Task.WhenAll(failedResponse.Result.Select(e => ConvertToErrorItem(requestManager, inputProps, e)))).ToList();
                                            result = UnsuccessResult.Create(message, traceCode, errorItems, response);
                                            dispatcherMessage.EndPointResponse = result.ToSafeJson();
                                            break;
                                        }
                                    case (int)SahandStatus.Authentication:
                                    case (int)SahandStatus.Authorization:
                                    case (int)SahandStatus.Timeout:
                                    case (int)SahandStatus.InternalServerError:
                                    default:
                                        {
                                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, failedResponse.Result[0].Code.ToSafeString());
                                            result = UnsuccessResult.Create(message, traceCode, errorItems, response);
                                            dispatcherMessage.EndPointResponse = result.ToSafeJson();
                                        }
                                        break;
                                }
                            }
                            else
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);
                                result = UnsuccessResult.Create(message, traceCode, errorItems, response);
                                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                            }
                            break;
                        }
                    default:
                        {
                            var traceCode = dispatcherMessage.GetExtraValue<string>(MediatorConst.TraceCode).ToSafeLong();
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);

                            var result = UnsuccessResult.Create(message, traceCode, errorItems, response);
                            dispatcherMessage.EndPointResponse = result.ToSafeJson();
                        }
                        break;
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods        

        private static void CreateHeaderRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var option = dispatcherMessage.ApiOptions;
            var basicAuth = HeadersHelper.GenerateBasicAuth(option[MediatorConst.SharedSecret], option[MediatorConst.Username]);
            var headerKeyValues = new Dictionary<string, string>
            {
                {MediatorConst.Authorization, basicAuth},
                {MediatorConst.Accept, MediatorConst.JsonContentType },
                {MediatorConst.ContentType, MediatorConst.JsonContentType }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValues);

            requestManager.SetHarimSignature(dispatcherMessage, option[MediatorConst.PrivateKey], null, new[] { MediatorConst.ClientIp, MediatorConst.AcceptVersion, MediatorConst.Authorization, MediatorConst.Host, MediatorConst.Signature });
        }

        private async Task<ErrorItemWithValue> ConvertToErrorItem(IRequestManager requestManager, Dictionary<string, string> props, SahandUnsuccesResponseResult error)
        {
            var errorMessage = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, error.Code);

            return new ErrorItemWithValue()
            {
                Code = errorMessage.RsCode,
                Desc = error.Description,
                ParamName = error.Param,
                ParamPath = props.FirstOrDefault(p => p.Key.IndexOf(error.Param, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? error.Param,
                Values = error.Values
            };
        }

        private static Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "trace" , nameof(InputRequest.Trace) },
                        { "tokenRequestorId" , nameof(InputRequest.TokenRequestorId) },
                        { "correlationId" , nameof(InputRequest.CorrelationId) },
                        { "tokenUniqueReference" , nameof(InputRequest.TokenUniqueReference) },
                        { "EncActivationCode" , nameof(InputRequest.EncActivationCode) },
                     };
        }

        #endregion
    }
}