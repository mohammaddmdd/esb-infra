using Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Helpers;
using Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Models;
using Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Shared;
using Microsoft.Extensions.Logging;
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
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using HeaderHelper = Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Helpers.HeaderHelper;

namespace Mediator.Ex.Diba.InquiryOfSayadChequeStatus
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var certificateFingerPrint = dispatcherMessage.ApiOptions[Const.CertificateKey];
                //var certificate = await AuthorizationHelper.GetCertificate(cacheService, certificateFingerPrint, logger);
                var dibaPfx = CommonHelper.GetConfig(dispatcherMessage, "DibaPfx");
                var dibaCertPass = CommonHelper.GetConfig(dispatcherMessage, "DibaCertPass");

                var rawPfx = Convert.FromBase64String(dibaPfx);
                var certificate = new X509Certificate2(
                    rawPfx,
                    dibaCertPass,
                    X509KeyStorageFlags.Exportable
                );

                var outputRequest = OutputRequest.Create(inputRequest).ToJson();
                var encOutputRequest = AuthorizationHelper.Encrypt(outputRequest, certificate, logger);
                var trackId = CreateTrackId(dispatcherMessage);
                CalculateHeaderOutputRequest(dispatcherMessage, trackId);
                CalculateSignHeaderAsync(dispatcherMessage, certificate, logger, encOutputRequest, trackId);

                dispatcherMessage.SecondaryBodyBytes = encOutputRequest.ConvertToBytes();

                dispatcherMessage.ContentType = Const.ApplicationJsonKey;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                Result result = null;
                var dibaResultMessage = await GetDibaResultMessage(dispatcherMessage, requestManager);
                

                if (dibaResultMessage.RsCode == 1)
                {
                    var certificateFingerPrint = dispatcherMessage.ApiOptions[Const.CertificateKey];
                    //var certificate = await AuthorizationHelper.GetCertificate(cacheService, certificateFingerPrint, logger);

                    var dibaPfx = CommonHelper.GetConfig(dispatcherMessage, "DibaPfx");
                    var dibaCertPass = CommonHelper.GetConfig(dispatcherMessage, "DibaCertPass");

                    var rawPfx = Convert.FromBase64String(dibaPfx);
                    var certificate = new X509Certificate2(
                        rawPfx,
                        dibaCertPass,
                        X509KeyStorageFlags.Exportable
                    );

                    VerifySign(dispatcherMessage, certificate, logger);
                    string response = CalculateSayadResponse(dispatcherMessage, certificate, logger);
                    result = await CalculateSayadResult(requestManager, response);
                }
                else
                    result = Result.Create(dibaResultMessage);

                dispatcherMessage.ResponseHeaders = null;
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = Const.ApplicationJsonKey;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethod

        #region Outflow Methods

        private bool VerifySign(DispatcherMessage dispatcherMessage, X509Certificate2 certificate, ILogger logger)
        {
            if (!dispatcherMessage.ResponseHeaders.TryGetValue(Const.xJwsSignatureKey, out var signature))
                throw new MediatorException(Const.NotFoundSignatureInHeader, 0);

            var isValid = AuthorizationHelper.Verify(signature.FirstOrDefault(), certificate, logger, dispatcherMessage.EndPointResponse, true);
            if (!isValid)
                throw new MediatorException(Const.VerifySingatureIsFailed, 0);
            else
                return true;
        }

        private async Task<Message> GetDibaResultMessage(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            if (!dispatcherMessage.ResponseHeaders.TryGetValue(Const.RetCodeKey, out var retCode))
                throw new MediatorException(Const.NotFoundRetCodeInHeader, 0);

            Message dibaResultMessage = await requestManager.GetThirdPartyResultMessages(Const.ResourceName, retCode.FirstOrDefault());
            return dibaResultMessage;
        }

        private string CalculateSayadResponse(DispatcherMessage dispatcherMessage, X509Certificate2 certificate, ILogger logger)
        {
            if (dispatcherMessage.ContentType.Contains(Const.ApplicationJoseJsonKey))
            {
                try
                {
                    return AuthorizationHelper.Decrypt(dispatcherMessage.EndPointResponse, certificate, logger);
                }
                catch (Exception)
                {
                    throw new MediatorException(Const.DecryptResponseIsFailed, 0);
                }
            }
            else
            {
                return dispatcherMessage.EndPointResponse;
            }
        }

        private async Task<Result> CalculateSayadResult(IRequestManager requestManager, string response)
        {
            var dibaResponse = response.JsonDeserialize<DibaResponse>();
            Message sayadResultMessage = await requestManager.GetThirdPartyResultMessages(Const.ResourceName, dibaResponse?.ResponseData?.ChequeInquiryStatus?.ErrorCode);

            if (dibaResponse == null)
                throw new MediatorException(Const.ResponseIsNull, 0);

            return Result.Create(sayadResultMessage, dibaResponse.ResponseData);

        }
        #endregion

        private void CalculateHeaderOutputRequest(DispatcherMessage dispatcherMessage, string trackId)
        {
            var isMQ = dispatcherMessage.ApiOptions[Const.IsMQKey].ToSafeBool();

            var headers = new Dictionary<string, string>
            {
                { Const.TrackIdKey, trackId },
                { Const.HeaderUserNameKey, dispatcherMessage.ApiOptions[Const.UsernameKey] },
                { Const.HeaderPasswordKey, dispatcherMessage.ApiOptions[Const.PasswordKey] },
            };
            if (isMQ)
                headers.Add(Const.ServiceIdHeaderKey, dispatcherMessage.ApiOptions[Const.ServiceIdConfigKey]);

            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }
        
        private string CreateTrackId(DispatcherMessage dispatcherMessage)
        {
            var today = PersianDateTimeHelper.Now.ToString("yyyyMMdd");
            var partOfUsername = dispatcherMessage.ApiOptions[Const.UsernameKey].Substring(0, 4);
            string trakCode = $"{partOfUsername}{today}{GenerateRandomString()}";
            return trakCode;
        }
        
        private string GenerateRandomString()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[12];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            var finalString = new string(stringChars);
            return finalString;
        }
        
        private void CalculateSignHeaderAsync(DispatcherMessage dispatcherMessage, X509Certificate2 certificate, ILogger logger, string payload, string TrackId)
        {
            var extraHeaders = new Dictionary<string, object> { { Const.TrackIdKey, TrackId } };
            var signature = AuthorizationHelper.Sign(payload, certificate, logger, true, extraHeaders, true);
            HeaderHelper.AddHeader(dispatcherMessage, Const.xJwsSignatureKey, signature);
        }

        #endregion
    }
}
