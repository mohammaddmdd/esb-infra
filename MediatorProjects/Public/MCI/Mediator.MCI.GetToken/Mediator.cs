using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Diagnostics;

namespace Mediator.MCI.GetToken
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var enabledCache = SystemSettings.RequestManagerOptions.MediatorOptions["MCITokenCacheEnable"].ToSafeBool();
            dispatcherMessage.TotalApiProgressTimeOut = TimeSpan.FromMinutes(2);
            try
            {
                if (enabledCache)
                {
                    var stopWatch = Stopwatch.StartNew();

                    var token = await cacheService.GetKey<string>("MCIToken");

                    stopWatch.Stop();
                    logger.MediatorInFlowData($"FirstCachedCall:{stopWatch.ElapsedMilliseconds}ms");

                    if (string.IsNullOrEmpty(token))
                    {
                        stopWatch = Stopwatch.StartNew();

                        await cacheService.GetLock("MCILock");

                        stopWatch.Stop();
                        logger.MediatorInFlowData($"MCILockTime:{stopWatch.ElapsedMilliseconds}ms");

                        stopWatch = Stopwatch.StartNew();

                        token = await cacheService.GetKey<string>("MCIToken");

                        stopWatch.Stop();
                        logger.MediatorInFlowData($"SecondCachedCall:{stopWatch.ElapsedMilliseconds}ms");

                        if (token == null)
                            CreateRequest(dispatcherMessage, logger);
                        else
                            CalcResponse(dispatcherMessage, token, logger);
                    }
                    else
                        CalcResponse(dispatcherMessage, token, logger);
                }
                else
                    CreateRequest(dispatcherMessage, logger);
            }
            catch (Exception ex)
            {
                if (enabledCache)
                    await cacheService.ReleaseLock("MCILock");
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var enabledCache = SystemSettings.RequestManagerOptions.MediatorOptions["MCITokenCacheEnable"].ToSafeBool();

            try
            {
                var xmlElement = XElement.Load(new MemoryStream(Encoding.UTF8.GetBytes(dispatcherMessage.EndPointResponse)));
                var tokenResult = xmlElement.GetXmlPropValue("GetTokenResult");
                if (string.IsNullOrEmpty(tokenResult))
                    throw new MediatorException("MciGetTokenNull", 3563);

                var userName = SystemSettings.RequestManagerOptions.MediatorOptions["MCIUsername"];
                var password = SystemSettings.RequestManagerOptions.MediatorOptions["MCIPassword"];
                tokenResult = GeNewtPassword(userName, password, tokenResult);

                dispatcherMessage.SetExtraValue("MCIToken", tokenResult);

                if (enabledCache)
                {
                    var mciExpireTime = SystemSettings.RequestManagerOptions.MediatorOptions["MCIExpireTime"].ToSafeInt(60);
                    var tokenExpiresIn = TimeSpan.FromSeconds(mciExpireTime);
                    await cacheService.SetAsync("MCIToken", tokenResult, tokenExpiresIn);
                }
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
            finally
            {
                if (enabledCache)
                    await cacheService.ReleaseLock("MCILock");
            }
        }

        #region private Methods

        private static string GeNewtPassword(string userName, string pwd, string token)
        {
            return Hash(userName.ToUpper() + "|" + pwd + "|" + token);
        }

        private static string Hash(string toHash)
        {
            // First we need to convert the string into bytes, which means  using a text encoder.
            var enc = Encoding.ASCII.GetEncoder();
            // Create a buffer large enough to hold the string
            var data = new byte[toHash.Length];
            enc.GetBytes(toHash.ToCharArray(), 0, toHash.Length, data, 0, true);
            // This is one implementation of the abstract class MD5.
            MD5 md5 = new MD5CryptoServiceProvider();
            var result = md5.ComputeHash(data);
            return BitConverter.ToString(result).Replace("-", "").ToLower();
        }

        private void CalcResponse(DispatcherMessage dispatcherMessage, string token, ILogger logger)
        {
            logger.MediatorInFlowData("ReadTokenFromCached");
            dispatcherMessage.SetExtraValue("MCIToken", token);
            dispatcherMessage.IsPreMediationStep = true;
        }

        private void CreateRequest(DispatcherMessage dispatcherMessage, ILogger logger)
        {
            logger.MediatorInFlowData("ServiceCallToGetToken");
            var requestXml = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ns=""http:/10.20.8.200:8014/"">
                                               <soapenv:Header/>
                                               <soapenv:Body>
                                                  <ns:GetToken/>
                                               </soapenv:Body>
                                            </soapenv:Envelope>";

            dispatcherMessage.SecondaryBodyBytes = requestXml.ConvertToBytes();
            dispatcherMessage.ContentType = "text/xml";
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.EndPointModel.MethodName = "";
        }

        #endregion
    }
}
