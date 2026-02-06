using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Proxy.CallEsbV4.Helpers;
using Mediator.Proxy.CallEsbV4.Shared;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Linq;
using System;

//ESBEX-2936
namespace Mediator.Proxy.CallEsbV4
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var apiKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.EsbApiKey);
                var privateKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PrivateKey);

                var headers = await EsbSignRequest( new Uri(dispatcherMessage.GetEndPoint()), dispatcherMessage.BodyBytes, apiKey, privateKey, logger);

                foreach (var header in headers.Where(x => x.Key.ToLower() != MediatorConst.AcceptVersion))
                {
                    if (!dispatcherMessage.RequestHeaders.ContainsKey(header.Key))
                        dispatcherMessage.RequestHeaders.Add(header.Key, header.Value);
                    else
                        dispatcherMessage.RequestHeaders[header.Key] = header.Value;
                }

                if (!dispatcherMessage.RequestHeaders.ContainsKey(MediatorConst.RequestGUID))
                    dispatcherMessage.RequestHeaders.Add(MediatorConst.RequestGUID, new[] { dispatcherMessage.RequestId });
                else
                    dispatcherMessage.RequestHeaders[MediatorConst.RequestGUID] = new[] { dispatcherMessage.RequestId };

                if (!dispatcherMessage.RequestHeaders.ContainsKey(MediatorConst.OriginalApiKey))
                    dispatcherMessage.RequestHeaders.Add(MediatorConst.OriginalApiKey, new[] { dispatcherMessage.Client.ApiKey });
                else
                    dispatcherMessage.RequestHeaders[MediatorConst.OriginalApiKey] = new[] { dispatcherMessage.Client.ApiKey };

                dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                throw new MediatorException(message.FaMessage, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SetExtraValue(MediatorConst.HttpStatusCode, dispatcherMessage.StatusCode.ToString());
                dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods

        private static async Task<Dictionary<string, string[]>> EsbSignRequest(Uri uri, byte[] requestBody, string apiKey, string privateKey, ILogger logger)
        {
            byte[] signedData;
            Dictionary<string, string[]> header;
            var pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
            var dataToSign = Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{apiKey}#").Concat(requestBody).ToArray();

            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(privateKey);
                var rsaParams = rsa.ExportParameters(true);
                signedData = HashAndSignBytes(dataToSign, rsaParams, logger);
            }
            var base64String = Convert.ToBase64String(signedData);
            header = new Dictionary<string, string[]>
            {
                { "Signature", new[] {base64String } },
                { "ApiKey",new[]{ apiKey } },
                { "Accept-Version",new[]{"2"} }
            };
            logger.LogInformation($"SignRequest {apiKey} Create.");
            return await Task.FromResult(header);
        }

        private static byte[] HashAndSignBytes(byte[] dataToSign, RSAParameters key, ILogger logger)
        {
            try
            {
                using (var rsAalg = new RSACryptoServiceProvider())
                {
                    rsAalg.ImportParameters(key);
                    return rsAalg.SignData(dataToSign, new SHA1CryptoServiceProvider());
                }
            }
            catch (CryptographicException e)
            {
                logger.LogError(e, e.Message);
                throw;
            }
        }

        #endregion
    }
}