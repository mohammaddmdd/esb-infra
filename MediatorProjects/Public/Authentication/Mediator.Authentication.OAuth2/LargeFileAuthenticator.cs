using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Mediator.Authentication.OAuth2
{
    internal class LargeFileAuthenticator
    {
        internal void Authenticate(RequestContext requestContext, ClientModel client, ILogger logger)
        {
            requestContext.Items.TryGetValue("RequestBodyInBytes", out var requestBodyInBytes);
            if (requestBodyInBytes == null)
                throw new MediatorException("RequestBodyInBytes is null", 0);

            string signature = requestContext.Request.Headers.GetValue("Signature").FirstOrDefault();
            if (string.IsNullOrWhiteSpace(signature))
                throw new MediatorException("Signature is null", 0);


            if (!CheckSignature(requestContext.Request.BodyStream, client, signature))
                throw new MediatorException("invalid signature", 0);

            requestContext.Request.BodyStream.Position = 0;

            if (ShouldBuffer(requestContext))
                UploadFiles(requestContext, logger);
        }

        #region private methods
        private bool ShouldBuffer(RequestContext requestContext)
        {
            var reqResp = (RequestResponseModel)requestContext.RequestResponse;

            if (reqResp.Module.RequestModuleApi.BufferBigSizeReq != null)
                return (bool)reqResp.Module.RequestModuleApi.BufferBigSizeReq;

            return reqResp.Module.BufferBigSizeReq;
        }

        private void UploadFiles(RequestContext requestContext, ILogger logger)
        {
            var filename = $"{Guid.NewGuid().ToString("N")}.txt";
            string basePath = $"/{SystemSettings.RequestManagerOptions.LargeFileSftpPath.Trim('/')}";
            var reqFolder = $"{DateTime.Now.ToString("yyyyMMdd")}_{Guid.NewGuid().ToString("N")}";
            var fullFileName = $"{basePath}/{reqFolder}/{filename}";
            var SftpProvider = new SftpProvider();

            if (!SftpProvider.UploadStreamToSftp(requestContext.Request.BodyStream, filename, logger, basePath, reqFolder))
            {
                Task.Run(() => SftpProvider.DeleteUploadedFiles(fullFileName, logger));
                throw new MediatorException($"Sftp: Failed to Upload All content.", 0);
            }
            requestContext.Request.BodyStream.Position = 0;
            requestContext.Request.LargeFilePaths = new List<string>() { fullFileName };
        }

        private bool CheckSignature(Stream stream, ClientModel client, string signature)
        {
            var rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(client.PublicKey);

            using (var sha512 = SHA512.Create())
            {
                var hash = sha512.ComputeHash(stream);
                return IsVerified(rsa, signature, hash);
            }
        }

        private bool IsVerified(RSACryptoServiceProvider rsa, string signature, byte[] datatToVerify)
        {

            datatToVerify = datatToVerify ?? new byte[0];
            try
            {
                if (rsa.VerifyData(datatToVerify, HashAlgorithmName.SHA512.ToString(), Convert.FromBase64String(signature)))
                    return true;

                return false;
            }
            catch (Exception ex) when (ex is ArgumentNullException || ex is ArgumentException || ex is FormatException)
            {
                throw new MediatorException($"invalid signature: {signature} - ex.Message : {ex.Message}", 0);
            }
        }
        #endregion
    }
}
