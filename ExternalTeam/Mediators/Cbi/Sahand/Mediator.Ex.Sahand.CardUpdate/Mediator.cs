using Polly;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Sahand.CardUpdate.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using HeaderHelper = Mediator.Ex.Sahand.CardUpdate.Helpers.HeaderHelper;
using Mediator.Ex.Sahand.CardUpdate.Shares;

namespace Mediator.Ex.Sahand.CardUpdate
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                inputRequest.Validate();

                var encryptedCardInfo = EncryptionHelper.EncryptAes(inputRequest.CardInfo.ToJson().ConvertToBytes(), dispatcherMessage.ApiOptions["Ex-Sahand-AcquirerPublicKeyPem"], logger);

                var outputRequest = OutputRequestModel.Set(inputRequest, encryptedCardInfo);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.SetExtraValue("TraceCode", inputRequest.Trace);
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
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                List<ErrorItem> errorItems = null;
                SahandResponse response = null;
                Policy<SahandResponse>
                    .Handle<Exception>()
                    .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SahandFailedResponse>())
                    .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<SahandSuccessResponse>());

                var traceCode = dispatcherMessage.GetExtraValue<int>("TraceCode");

                switch (response)
                {
                    case SahandSuccessResponse successResponse:
                        message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = Result.SetSuccess(message, successResponse).ToJson();
                        break;
                    case SahandFailedResponse failedResponse:
                        switch (failedResponse.Status)
                        {
                            case Status.Business:
                                {
                                    message = await requestManager.GetResultMessageByRsCode(1651);
                                    var inputProps = ExtractInputProperties();
                                    errorItems = (await Task.WhenAll(failedResponse.FailedResult.Select(e => ConvertToErrorItem(requestManager, inputProps, e)))).ToList();
                                    dispatcherMessage.EndPointResponse = Result.SetFailed(message, traceCode, errorItems).ToJson();
                                    break;
                                }
                            case Status.Authentication:
                            case Status.Authorization:
                            case Status.Timeout:
                            case Status.InternalServerError:
                            default:
                                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("CbiSahand", failedResponse.FailedResult[0].Code);
                                dispatcherMessage.EndPointResponse = Result.SetFailed(message, traceCode, errorItems).ToJson();
                                break;
                        }
                        break;
                    default:
                        {
                            message = await requestManager.GetResultMessageByRsCode(1651);
                            dispatcherMessage.EndPointResponse = Result.SetFailed(message, traceCode, errorItems).ToJson();
                        }
                        break;
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        //private void CreateHeaderRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        //{
        //    var headerKeyValues = new Dictionary<string, string>
        //    {
        //        {MediatorConst.Authorization, CreateBasicAuth(dispatcherMessage)},
        //        {MediatorConst.Host, dispatcherMessage.ApiOptions[MediatorConst.SahandHostName]},
        //        {MediatorConst.AcceptVersion, "3"},
        //        {MediatorConst.Accept, MediatorConst.JsonContentType },
        //    };

        //    HeaderHelper.AddOrUpdateRange(dispatcherMessage, headerKeyValues);

        //    var sahandPrivateKey = dispatcherMessage.ApiOptions["SahandAcquirerPrivateKey"];
        //    // requestManager.SetHarimSignature(dispatcherMessage, sahandPrivateKey, null, new[] { "ClientIP", "Accept-Version" });
        //    requestManager.SetHarimSignature(dispatcherMessage, sahandPrivateKey, null, new[] { MediatorConst.ClientIP, MediatorConst.AcceptVersion, MediatorConst.Authorization, MediatorConst.Accept });
        //}
        private static void CreateHeaderRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var option = dispatcherMessage.ApiOptions;
            var headerKeyValues = new Dictionary<string, string>
            {
                {MediatorConst.Authorization, HeaderHelper.GenerateBasicAuth(option[MediatorConst.SharedSecret], option[MediatorConst.Username])},
                {MediatorConst.Accept, MediatorConst.JsonContentType },
                {MediatorConst.ContentType, MediatorConst.JsonContentType }
            };

            HeaderHelper.AddOrUpdateRange(dispatcherMessage, headerKeyValues);

            var privateKey = dispatcherMessage.ApiOptions[MediatorConst.privateKey];
            requestManager.SetHarimSignature(dispatcherMessage, privateKey, null, new[] { MediatorConst.ClientIp, MediatorConst.AcceptVersion, MediatorConst.Authorization, MediatorConst.Host, MediatorConst.Signature });
        }


        private async Task<ErrorItem> ConvertToErrorItem(IRequestManager requestManager, Dictionary<string, string> props, SahandError error)
        {
            var errorMessage = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode("CbiSahand", error.Code);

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
                        { "trace" , "Trace" },
                        { "iranianPaymentAccountReference" , "IranianPAR" },
                        { "artWork" , "ArtWork" },
                        { "encCardInfo.pan" , "CardInfo.Pan" },
                        { "encCardInfo.expireDate" , "CardInfo.ExpireDate" },
                        { "encCardInfo.cvv2" , "CardInfo.Cvv2" },
                     };
        }

        #endregion
    }
}
