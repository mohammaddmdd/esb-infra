using Polly;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Sahand.CardTokensInquiry.Models;
using Mediator.Ex.Sahand.CardTokensInquiry.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sahand.CardTokensInquiry.Models.SubModels;
using Mediator.Ex.Sahand.CardTokensInquiry.Helpers;

namespace Mediator.Ex.Sahand.CardTokensInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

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
                Response response = null;
                Policy<Response>
                    .Handle<Exception>()
                    .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnSuccessResponse>())
                    .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponse>());

                var trace = dispatcherMessage.GetExtraValue<string>(SahandConst.Trace);
                dispatcherMessage.EndPointResponse = await GenerateEndPointResponse(response, requestManager, trace);
                dispatcherMessage.ContentType = SahandConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Medthods

        private async Task<string> GenerateEndPointResponse(Response response, IRequestManager requestManager, string trace)
        {
            var endPointResponse = string.Empty;
            List<ErrorItem> errorItems = null;
            Message message;
            switch (response)
            {
                case SuccessResponse successResponse:
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    endPointResponse = Result.CreateSuccess(message, successResponse).ToJson();
                    break;
                case UnSuccessResponse failedResponse:
                    switch (failedResponse.Status)
                    {
                        case (int)SahandStatusType.BusinessException:
                            {
                                message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);
                                errorItems = (await Task.WhenAll(failedResponse.Result.Select(e => ConvertToErrorItem(requestManager, ExtractInputProperties(), e)))).ToList();
                                endPointResponse = Result.CreateUnsuccess(message, trace, errorItems).ToJson();
                                break;
                            }
                        case (int)SahandStatusType.AuthenticationException:
                        case (int)SahandStatusType.AuthorizationException:
                        case (int)SahandStatusType.Timeout:
                        case (int)SahandStatusType.InternalServerError:
                        default:
                            message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(SahandConst.SourceName, failedResponse.Result[0].Code);
                            endPointResponse = Result.CreateUnsuccess(message, trace, errorItems).ToJson();
                            break;
                    }
                    break;
                default:
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.OperationFailedProblem);
                        endPointResponse = Result.CreateUnsuccess(message, trace, errorItems).ToJson();
                    }
                    break;
            }
            return endPointResponse;
        }

        private static Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "trace" , "Trace" },
                        { "iranianPaymentAccountReference" , "IranianPAR" },                        
                     };
        }

        private async Task<ErrorItem> ConvertToErrorItem(IRequestManager requestManager, Dictionary<string, string> props, FailedResponseResult error)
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
                {SahandConst.ContentType, SahandConst.JsonContentType }
            };

            HeadersHelper.AddOrUpdateRange(dispatcherMessage, headerKeyValues);

            var privateKey = dispatcherMessage.ApiOptions[SahandConst.AcquirerPrivateKey];
            requestManager.SetHarimSignature(dispatcherMessage, privateKey, null, new[] { SahandConst.ClientIp, SahandConst.AcceptVersion, SahandConst.Authorization, SahandConst.Host, SahandConst.Signature });
        }
        #endregion
    }
}
