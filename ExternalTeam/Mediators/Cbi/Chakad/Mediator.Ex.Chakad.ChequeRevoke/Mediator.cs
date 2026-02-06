using Jose;
using Mediator.Ex.Chakad.ChequeRevoke.Helpers;
using Mediator.Ex.Chakad.ChequeRevoke.Models;
using Mediator.Ex.Chakad.ChequeRevoke.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Ex.Chakad.ChequeRevoke
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                //var tbs = GenerateTBS(inputRequest);
                var chakadRequest = outputRequest.ToSafeJson();
                CalculateHeaders(dispatcherMessage, logger, chakadRequest);      
                
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ChequeRevokeConsts.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = chakadRequest.ConvertToBytes();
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
                Message message;
                Result result;
                var requestTraceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(ChequeRevokeConsts.RequestTraceId, out var headerTraceId))
                    requestTraceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);                    
                    result = Result.CreateSuccess(message, requestTraceId);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                    result = await GenerateUnsuccessResult(dispatcherMessage, requestManager, requestTraceId);

                dispatcherMessage.ResponseHeaders = null;
                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ContentType = ChequeRevokeConsts.JsonContentType;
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

        #region PRIVATE METHODS
        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, ILogger logger, string chakadRequest)
        {
            var payload = dispatcherMessage.GetExtraValue<string>(ChequeRevokeConsts.Payload);
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Ex.Chakad.HeaderCalculator NotFound Step", 0);

            payload += chakadRequest;

            var auth = $"{dispatcherMessage.ApiOptions[ChequeRevokeConsts.ChakadUserName]}:{dispatcherMessage.ApiOptions[ChequeRevokeConsts.ChakadPassword]}";
            var signature = GenerateJwt(dispatcherMessage,logger, payload, true, detachPayload: true);

            var headersDictionary = new Dictionary<string, string>()
            {
                { ChequeRevokeConsts.Authorization, $"{ChequeRevokeConsts.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}" },
                { ChequeRevokeConsts.JwsSignature, signature },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        public static string GenerateJwt(DispatcherMessage dispatcherMessage, ILogger logger, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
        {
            try
            {
                var chakadPfx = CommonHelper.GetConfig(dispatcherMessage, "ChakadPfx");
                var chakadCertPass = CommonHelper.GetConfig(dispatcherMessage, "ChakadCertPass");

                var rawPfx = Convert.FromBase64String(chakadPfx);
                var certificate = new X509Certificate2(
                    rawPfx,
                    chakadCertPass,
                    X509KeyStorageFlags.Exportable
                );

                var certificateString = Convert.ToBase64String(certificate.Export(X509ContentType.Cert), Base64FormattingOptions.None);


                if (extraHeaders == null)
                    extraHeaders = new Dictionary<string, object>();

                if (addCertificateHeader)
                    extraHeaders.Add("x5c", new[] { certificateString });

                var options = new JwtOptions
                {
                    DetachPayload = detachPayload
                };
                var token = JWT.Encode(payload, certificate.GetRSAPrivateKey(), JwsAlgorithm.RS256, extraHeaders, options: options);
                return token;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "GenerateJwtExc");
                throw;
            }

        }

        private string GenerateTBS(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;
            var revokeCheque = inputRequest.RevokeCheque;
            var tbsStringBuilder = new StringBuilder();
            tbsStringBuilder
                .Append(revokeCheque.SayadId).Append('|')
                .Append(revokeCheque.RevokeDate).Append('|')
                .Append(revokeCheque.Revoker.IdCode).Append('|')
                .Append(revokeCheque.Revoker.IdType).Append('|')
                .Append(revokeCheque.Revoker.ShahabId).Append('|')
                .Append(!string.IsNullOrEmpty(revokeCheque.RevokerAgent?.IdCode) ? revokeCheque.RevokerAgent.IdCode : "").Append('|')
                .Append(!string.IsNullOrEmpty(revokeCheque.RevokerAgent?.IdType.ToString()) ? revokeCheque.RevokerAgent.IdType.ToString() : "").Append('|')
                .Append(!string.IsNullOrEmpty(revokeCheque.RevokerAgent?.ShahabId) ? revokeCheque.RevokerAgent.ShahabId : "");
            return tbsStringBuilder.ToString();
        }

        private async Task<Result> GenerateUnsuccessResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string requestTraceId)
        {
            Result result;
            BaseUnsuccessResponse response = null;
            Policy<BaseUnsuccessResponse>
                .Handle<Exception>()
                .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessValidationResponse>())
                .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponse>());

            var message = await requestManager.GetThirdPartyResultMessages(ChequeRevokeConsts.SourceName, response?.ErrorCode);

            switch (response)
            {
                case UnsuccessResponse failedResponse:
                    {
                        result = Result.CreateUnsuccess(message, requestTraceId);
                        break;
                    }
                case UnsuccessValidationResponse unsuccessValidation:
                    {
                        var errorMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                        var errors = GenerateError(unsuccessValidation, errorMessage);
                        result = Result.CreateUnsuccess(message, requestTraceId, errors);
                        break;
                    }
                default:
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                        result = Result.CreateUnsuccess(message, requestTraceId);
                        break;
                    }
            }
            return result;
        }
        
        private List<ErrorItem> GenerateError(UnsuccessValidationResponse unsuccessResponse, Message errorMessage)
        {
            if (unsuccessResponse == null || !unsuccessResponse.ErrorMessage.Any())
                return null;

            var errorList = unsuccessResponse.ErrorMessage?.Where(e => !e.Key.Trim().Contains(' '))?
                .Select(e =>
                new ErrorItem
                {
                    Desc = errorMessage.FaMessage,
                    Code = errorMessage.RsCode,
                    ParamName = e.Key.Split('.').LastOrDefault(),
                    ParamPath = e.Key
                })?.ToList();
            return errorList;
        }
        #endregion
    }
}
