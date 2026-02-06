using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.TaxPayer.BankTransactionRequest.Shares;
using Mediator.Ex.TaxPayer.AccountBalanceRequest.Helpers;
using Mediator.Ex.TaxPayer.AccountBalanceRequest.Models;
using Mediator.Ex.TaxPayer.AccountBalanceRequest.Shared;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Text;
using System.IO;
using System;
using System.Linq;
using Mediator.Ex.TaxPayer.AccountBalanceRequest.Models.SubModels;

//ESBEX-3085
namespace Mediator.Ex.TaxPayer.AccountBalanceRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes?.ConvertToString()?.JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var outputRequest = OutputRequest.Set(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.ContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("AccountBalanceRequestResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);
              
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("AccountBalanceRequestResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                Result result;

                if (response.RsCode != (int)RsCodeType.SuccessResult)
                {
                    message = await requestManager.GetResultMessageByRsCode(response.RsCode);
                    result = FailedResult.CreateUnsuccessResult(message);
                }
                else
                {
                    message = new Message
                    {
                        RsCode = (int)RsCodeType.TaxPayerSuccessResponse,
                        EnMessage = MediatorConst.SuccessMessage
                    };
                    var aesKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.AesKey);
                    var resultDataList = response.ResultData?.Result?.Select(RspResult.Set).ToList();  
                    var resultData = resultDataList.ToSafeJson();
                    var encryptDtl = EncryptDtlResult(resultData, aesKey);

                    result = SuccessResult.CreateSuccessResult(message, encryptDtl);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.ContentType;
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

        #region Private Methods

        private static string EncryptDtlResult(string resultData, string aesKey)
        {
            var key = Convert.FromBase64String(aesKey);
            var iv = GenerateRandomNumber(16);
            var dataToEncrypt = Encoding.UTF8.GetBytes(resultData);
            var encryptedData = Encrypt(dataToEncrypt, key, iv);

            return Convert.ToBase64String(encryptedData);
        }

        public static byte[] Encrypt(byte[] dataToEncrypt, byte[] key, byte[] iv)
        {
            using AesCryptoServiceProvider aes = new()
            {
                Key = key,
                IV = iv,
                Padding = PaddingMode.PKCS7,
                Mode = CipherMode.CBC
            };
            using MemoryStream memoryStream = new MemoryStream();
            using CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write);
            cryptoStream.Write(dataToEncrypt, 0, dataToEncrypt.Length);
            cryptoStream.FlushFinalBlock();
            return memoryStream.ToArray();
        }

        public static byte[] GenerateRandomNumber(int length)
        {
            using (RNGCryptoServiceProvider rNG = new RNGCryptoServiceProvider())
            {
                byte[] randomNumber = new byte[length];
                rNG.GetBytes(randomNumber);
                return randomNumber;
            }
        }

        #endregion
    }
}