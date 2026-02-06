using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Authentication.OAuth2
{
    internal class MultiPartLargeFileAuthenticator
    {
        private ILogger _logger;
        private string _clientPublicKey = "";

        private SftpProvider _sftpProvider = new SftpProvider();
        private string _hashAlgorithm = HashAlgorithmName.SHA512.ToString();
        private string _boundary = "";

        internal async Task Authenticate(RequestContext requestContext, ClientModel client, ILogger logger)
        {
            _logger = logger;
            _clientPublicKey = client.PublicKey;

            var signature = GetSignature(requestContext);
            var files = await ExtractFiles(requestContext);

            VefifySign(signature, files);

            requestContext.Request.BodyStream.Position = 0;

            if (ShouldBuffer(requestContext))
                await UploadFiles(requestContext, logger, files);
        }

        #region private methods
        private async Task UploadFiles(RequestContext requestContext, ILogger logger, List<FileProperties> files)
        {
            await TryToUploadFiles(requestContext, files);

            if (!files.All(file => file.Uploaded))
            {
                Task.Run(() => _sftpProvider.DeleteUploadedFiles(files, logger));
                throw new MediatorException($"Sftp: Failed to Upload All Files. Broken Files: {string.Join(',', files.Where(file => !file.Uploaded).Select(file => file.FileName).ToArray())}", 0);
            }

            requestContext.Request.LargeFilePaths = files.Select(file => file.SftpPath).ToList();
        }

        private bool ShouldBuffer(RequestContext requestContext)
        {
            var reqResp = (RequestResponseModel)requestContext.RequestResponse;

            if (reqResp.Module.RequestModuleApi.BufferBigSizeReq != null)
                return (bool)reqResp.Module.RequestModuleApi.BufferBigSizeReq;

            return reqResp.Module.BufferBigSizeReq;
        }

        private void VefifySign(string signature, List<FileProperties> files)
        {
            var combined = Combine(files.Select(f => f.Hash).ToArray());

            if (!VerifySignatures(combined, signature))
            {
                throw new MediatorException($"invalid signature: {signature}", 0);
                //section.Body.Position = 0;
                //var b1 = section.Body.ReadByte();
                //var b2 = section.Body.ReadByte();
                //var b3 = section.Body.ReadByte();
                //if (b1 == 239 && b2 == 187 && b3 == 191)
                //{
                //	if (!VerifySignatures(section.Body, signatures[index]))
                //		throw new Exception();
                //}
                //else
                //throw new Exception();
            }
        }

        private byte[] Combine(params byte[][] arrays)
        {
            byte[] rv = new byte[arrays.Sum(a => a.Length)];
            int offset = 0;
            foreach (byte[] array in arrays)
            {
                Buffer.BlockCopy(array, 0, rv, offset, array.Length);
                offset += array.Length;
            }
            return rv;
        }

        private async Task TryToUploadFiles(RequestContext requestContext, List<FileProperties> files)
        {
            requestContext.Request.BodyStream.Position = 0;
            var reader = new MultipartReader(_boundary, requestContext.Request.BodyStream);
            var section = await reader.ReadNextSectionAsync();
            var index = 0;
            string basePath = $"/{SystemSettings.RequestManagerOptions.LargeFileSftpPath.Trim('/')}";
            var reqFolder = $"{DateTime.Now.ToString("yyyyMMdd")}_{Guid.NewGuid().ToString("N")}";
            while (section != null)
            {

                var fullFileName = $"{basePath}/{reqFolder}/{files[index].FileName}";
                files[index].SftpPath = fullFileName;

                files[index].Uploaded = _sftpProvider.UploadStreamToSftp(section.Body, files[index].FileName, _logger, basePath, reqFolder);
                if (!files[index].Uploaded)
                    return;

                section = await reader.ReadNextSectionAsync();
                index++;
            }
        }

        private bool VerifySignatures(byte[] hashes, string signature)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(_clientPublicKey);
                return IsVerified(rsa, signature, hashes);
            }
        }

        private bool IsVerified(RSACryptoServiceProvider rsa, string signature, byte[] datatToVerify)
        {
            datatToVerify = datatToVerify ?? new byte[0];
            try
            {
                if (rsa.VerifyData(datatToVerify, _hashAlgorithm, Convert.FromBase64String(signature)))
                    return true;

                return false;
            }
            catch (Exception ex) when (ex is ArgumentNullException || ex is ArgumentException || ex is FormatException)
            {
                throw new MediatorException($"invalid signature: {signature} - ex.Message : {ex.Message}", 0);
            }
        }

        private string GetSignature(RequestContext requestContext)
        {
            string signature = requestContext.Request.Headers.GetValue("Signature").FirstOrDefault();
            if (string.IsNullOrWhiteSpace(signature))
                throw new MediatorException("Signature is null", 0);

            return signature;
        }

        private async Task<List<FileProperties>> ExtractFiles(RequestContext requestContext)
        {
            List<FileProperties> files = new List<FileProperties>();

            _boundary = GetBoundary(MediaTypeHeaderValue.Parse(requestContext.Request.ContentType));
            var reader = new MultipartReader(_boundary, requestContext.Request.BodyStream);
            var section = await reader.ReadNextSectionAsync();
            while (section != null)
            {
                var filename = $"{Guid.NewGuid().ToString("N")}.txt";
                var file = new FileProperties()
                {
                    FileName = filename
                };
                files.Add(file);

                section.Body.Position = 0;

                using (var sha512 = SHA512.Create())
                {
                    file.Hash = sha512.ComputeHash(section.Body);
                }

                section = await reader.ReadNextSectionAsync();
            }

            if (files.Count == 0)
                throw new MediatorException("Multipart request Not contain any data", 0);

            return files;

        }

        private string GetBoundary(MediaTypeHeaderValue contentType)
        {
            var boundary = HeaderUtilities.RemoveQuotes(contentType.Boundary).Value;

            if (string.IsNullOrWhiteSpace(boundary))
            {
                throw new MediatorException($"invalid boundary : {boundary}", 0);
            }

            return boundary;
        }

        #endregion
    }
}
