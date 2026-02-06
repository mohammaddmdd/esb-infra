using Polly;
using System;
using System.Net;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Chakad.ChequeTransfer.Models;
using Mediator.Ex.Chakad.ChequeTransfer.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Chakad.ChequeTransfer.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.ChequeTransfer.Models.SubModels;
using Jose;
using System.Security.Cryptography.X509Certificates;

namespace Mediator.Ex.Chakad.ChequeTransfer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var receivers = GetReceivers(inputRequest.Transfer);
                var signers = GetSigners(inputRequest.Transfer);
                var outputRequest = OutputRequest.Create(inputRequest, receivers, signers);
                var chakadRequest = outputRequest.ToSafeJson();

                //var tbs = GenerateTBS(inputRequest);
                CalculateHeaders(dispatcherMessage, logger, chakadRequest);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ChequeTransferConsts.JsonContentType;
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

                if (dispatcherMessage.ResponseHeaders.TryGetValue(ChequeTransferConsts.RequestTraceId, out var headerTraceId))
                    requestTraceId = headerTraceId.FirstOrDefault();

                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                    if (response == null)
                        throw new MediatorException("Response is Null", (int)RsCodeType.UnknownError);
                    result = Result.CreateSuccess(message, requestTraceId, response);
                }
                else
                    result = await GenerateUnsuccessResult(dispatcherMessage, requestManager, requestTraceId);

                dispatcherMessage.ResponseHeaders = null;
                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ContentType = ChequeTransferConsts.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }


        #region PRIVATE METHODS

        private string SortAndConcat(List<ReceiverInputRequest> receivers)
        {
            var list = new List<string>();
            if (receivers != null && receivers.Any())
            {
                var sortedReceivers = receivers.Select(s => s).OrderBy(s => s.IdCode.ToSafeLong()).ToList();
                foreach (var receiver in sortedReceivers)
                {
                    list.Add(string.Join("_", receiver.IdCode, receiver.IdType, receiver?.ShahabId));
                }
            }
            return string.Join("|", list);
        }
        private async Task<Result> GenerateUnsuccessResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string requestTraceId)
        {
            Result result;
            BaseUnsuccessResponse response = null;
            Policy<BaseUnsuccessResponse>
                .Handle<Exception>()
                .Fallback((cancellationToken) => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessValidationResponse>())
                .Execute(() => response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponse>());

            var message = await requestManager.GetThirdPartyResultMessages(ChequeTransferConsts.SourceName, response?.ErrorCode);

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

        private List<ReceiverOutputRequest> GetReceivers(TransferInputRequest transfer)
        {
            if (transfer == null || transfer.Receivers == null || !transfer.Receivers.Any())
                return null;
            var receiverList = new List<ReceiverOutputRequest>();
            foreach (var receiver in transfer.Receivers)
            {
                var outputReceiver = ReceiverOutputRequest.Create(receiver);
                receiverList.Add(outputReceiver);
            }
            return receiverList;
        }
        private List<ChequeSignerOutputRequest> GetSigners(TransferInputRequest transfer)
        {
            if (transfer == null || transfer.Signers == null || !transfer.Signers.Any())
                return null;
            var signerList = new List<ChequeSignerOutputRequest>();
            foreach (var signer in transfer.Signers)
            {
                var outputReceiver = ChequeSignerOutputRequest.Create(signer);
                signerList.Add(outputReceiver);
            }
            return signerList;
        }

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, ILogger logger, string chakadRequest)
        {
            var signature = GetSignature(dispatcherMessage, logger, chakadRequest);
            var auth = $"{dispatcherMessage.ApiOptions[ChequeTransferConsts.ChakadUserName]}:{dispatcherMessage.ApiOptions[ChequeTransferConsts.ChakadPassword]}";

            var headersDictionary = new Dictionary<string, string>()
            {
                { ChequeTransferConsts.Authorization, $"{ChequeTransferConsts.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}" },
                { ChequeTransferConsts.JwsSignature, signature },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private static string GetSignature(DispatcherMessage dispatcherMessage, ILogger logger, string chakadRequest)
        {
            var payload = dispatcherMessage.GetExtraValue<string>(ChequeTransferConsts.Payload);
            if (string.IsNullOrEmpty(payload))
                throw new MediatorException("Mediator.Ex.Chakad.HeaderCalculator NotFound Step", 0);
            payload += chakadRequest;

            var signature = GenerateJwt(dispatcherMessage,logger, payload, true, detachPayload: true);
            return signature;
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
            var transfer = inputRequest.Transfer;
            var tbsStringBuilder = new StringBuilder();
            tbsStringBuilder
                .Append(transfer.SayadId).Append('|')
                .Append(transfer.GiveBack != null ? transfer.GiveBack : 0).Append('|')
                .Append(SortAndConcat(transfer.Receivers)).Append('|')
                .Append(transfer.AcceptTransfer).Append('|')
                .Append(!string.IsNullOrEmpty(transfer.Reason) ? transfer.Reason : string.Empty);
            return tbsStringBuilder.ToString();
        }
        #endregion
    }
}
