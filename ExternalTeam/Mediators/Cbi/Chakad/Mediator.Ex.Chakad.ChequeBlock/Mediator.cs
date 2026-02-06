using Polly;
using System;
using System.Net;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Chakad.ChequeBlock.Models;
using Mediator.Ex.Chakad.ChequeBlock.Shares;
using Mediator.Ex.Chakad.ChequeBlock.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Jose;
using System.Security.Cryptography.X509Certificates;
using Serilog.Core;

namespace Mediator.Ex.Chakad.ChequeBlock
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);
                var chakadRequest = outputRequest.ToSafeJson();

                //var tbs = GenerateTBS(inputRequest);
                 CalculateHeaders(dispatcherMessage, logger, chakadRequest);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ChequeBlockConst.JsonContentType;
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

                if (dispatcherMessage.ResponseHeaders.TryGetValue(ChequeBlockConst.RequestTraceId, out var headerTraceId))
                    requestTraceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Create(message, requestTraceId);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                    result = await GenerateUnsuccessResult(dispatcherMessage, requestManager, requestTraceId);

                dispatcherMessage.ResponseHeaders = null;
                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ContentType = ChequeBlockConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }


        #region PRIVATE METHODS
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

        private async Task<Result> GenerateUnsuccessResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string requestTraceId)
        {
            Result result;
            BaseUnsuccessResponse response = null;
            Policy<BaseUnsuccessResponse>
                .Handle<Exception>()
                .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessValidationResponse>())
                .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponse>());

            var message = await requestManager.GetThirdPartyResultMessages(ChequeBlockConst.SourceName, response?.ErrorCode);

            switch (response)
            {
                case UnsuccessResponse failedResponse:
                    {
                        result = Result.Create(message, requestTraceId);
                        break;
                    }
                case UnsuccessValidationResponse unsuccessValidation:
                    {
                        var errorMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters);
                        var errors = GenerateError(unsuccessValidation, errorMessage);
                        result = Result.Create(message, requestTraceId, errors);
                        break;
                    }
                default:
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                        result = Result.Create(message, requestTraceId);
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


        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, ILogger logger, string chakadRequest)
        {
            var signature = GetSignature(dispatcherMessage, logger, chakadRequest);
            var auth = $"{dispatcherMessage.ApiOptions[ChequeBlockConst.ChakadUserName]}:{dispatcherMessage.ApiOptions[ChequeBlockConst.ChakadPassword]}";

            var headersDictionary = new Dictionary<string, string>()
            {
                { ChequeBlockConst.Authorization, $"{ChequeBlockConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}" },
                { ChequeBlockConst.JwsSignature, signature },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private static string GetSignature(DispatcherMessage dispatcherMessage, ILogger logger , string chakadRequest)
        {
            var payload = dispatcherMessage.GetExtraValue<string>(ChequeBlockConst.Payload);
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Ex.Chakad.HeaderCalculator NotFound Step", 0);
            payload += chakadRequest;

            var signature = GenerateJwt(dispatcherMessage,logger, payload, true, detachPayload: true);
            return signature;
        }

        private string GenerateTBS(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;
            var blockCheque = inputRequest.BlockCheque;
            var blockerAgent = GetBlockerAgentTbs(inputRequest.BlockCheque.BlockerAgent);
            var tbsStringBuilder = new StringBuilder();
            tbsStringBuilder
                .Append(blockCheque.SayadId).Append('|')
                .Append(blockCheque.Blocker.IdCode).Append('|')
                .Append(blockCheque.Blocker.IdType).Append('|')
                .Append(blockCheque.Blocker.ShahabId).Append('|')
                .Append(blockCheque.ReasonCode).Append('|')
                .Append(blockCheque.LetterNumber ?? String.Empty).Append('|')
                .Append(blockCheque.LetterDate ?? String.Empty).Append('|')
                .Append(blockCheque.RequestDate).Append('|')
                .Append(blockerAgent);
            return tbsStringBuilder.ToString();
        }

        private string GetBlockerAgentTbs(Models.SubModels.BlockerAgentInputRequest blockerAgent)
        {
            if (blockerAgent == null)
                return string.Empty;
            var blockerAgentStringBuilder = new StringBuilder();
            blockerAgentStringBuilder
                .Append(blockerAgent.IdCode).Append('|')
                .Append(blockerAgent.IdType).Append('|')
                .Append(blockerAgent.ShahabId);
            return blockerAgentStringBuilder.ToString();
        }
        #endregion
    }
}
