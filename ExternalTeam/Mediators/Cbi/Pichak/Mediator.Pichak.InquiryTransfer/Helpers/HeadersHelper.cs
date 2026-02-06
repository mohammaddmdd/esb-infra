using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Pichak.InquiryTransfer.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using System.Security.Cryptography.X509Certificates;
using Jose;
using Microsoft.Extensions.Logging;

namespace Mediator.Pichak.InquiryTransfer.Helpers
{
    public  class HeadersHelper
    {
        public static void CalculateSignHeaderAsync(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, string payload)
        {
            var signature = GenerateJwt(dispatcherMessage, logger, payload, true, detachPayload: true);

            if (!dispatcherMessage.RequestHeaders.ContainsKey(InqueryTransferConsts.JwsSignature))
                dispatcherMessage.RequestHeaders.Add(InqueryTransferConsts.JwsSignature, new[] { signature });
            else
                dispatcherMessage.RequestHeaders[InqueryTransferConsts.JwsSignature] = new[] { signature };
        }

        public static void CalculateAuthHeader(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions[InqueryTransferConsts.Username]}:{dispatcherMessage.ApiOptions[InqueryTransferConsts.Password]}";
            if (!dispatcherMessage.RequestHeaders.ContainsKey(InqueryTransferConsts.Authorization))
                dispatcherMessage.RequestHeaders.Add(InqueryTransferConsts.Authorization, new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
            else
                dispatcherMessage.RequestHeaders[InqueryTransferConsts.Authorization] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };
        }

        public static string GenerateJwt(DispatcherMessage dispatcherMessage, ILogger logger, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
        {
            try
            {
                var pichakPfx = CommonHelper.GetConfig(dispatcherMessage, "PichakPfx");
                var pichakCertPass = CommonHelper.GetConfig(dispatcherMessage, "PichakCertPass");

                byte[] rawPfx = Convert.FromBase64String(pichakPfx);
                var certificate = new X509Certificate2(
                    rawPfx,
                    pichakCertPass,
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
    }
}
