using Mediator.Siagh.InitOrder.Helpers;
using Mediator.Siagh.InitOrder.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Siagh.InitOrder
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            Message message;
            StringBuilder builder = null;
            var isEncrypted = false;
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                if (string.IsNullOrEmpty(body))
                {
                    logger.LogWarning("BodyNull");
                    message = await requestManager.GetThirdPartyResultMessages("Ahkam", "20");
                    throw new MediatorException(message.FaMessage, 20);
                }

                var input = JObject.Parse(body);
                var encryptedKey = CommonHelper.ExtractData(input, "encryptedKey");
                var encryptedSignedMessage = CommonHelper.ExtractData(input, "encryptedSignedMessage");

                if (!string.IsNullOrEmpty(encryptedKey) && !string.IsNullOrEmpty(encryptedSignedMessage))
                {
                    isEncrypted = true;
                    var encryptMessage = TransferMessage.Set(encryptedKey, encryptedSignedMessage);

                    var decryptMessage = EncryptionHelper.DecryptMessage(encryptMessage, dispatcherMessage.ApiOptions["Ex-Siagh-PrivateKey"].ToString(), logger);
                    if (decryptMessage == null)
                    {
                        logger.LogWarning("ProblemInDecryptMessage");
                        message = await requestManager.GetThirdPartyResultMessages("Ahkam", "93");
                        throw new MediatorException(message.FaMessage, 93);
                    }

                    dispatcherMessage.SetExtraValue("IsEncrypted", isEncrypted);
                    builder = new StringBuilder();
                    builder.Append("***");
                    builder.Append(body);
                    body = decryptMessage.originalMessage.ConvertToString();
                    input = JObject.Parse(body);
                    logger.MediatorInFlowData($"originalMessage:{body}");

                    var VerifySignature = EncryptionHelper.VerifySignMessage(encryptMessage, decryptMessage, dispatcherMessage.ApiOptions["Ex-Siagh-PublicKey"].ToString(), logger);
                    if (!VerifySignature)
                    {
                        logger.LogWarning("InvalidSignature");
                        message = await requestManager.GetThirdPartyResultMessages("Ahkam", "94");
                        throw new MediatorException(message.FaMessage, 94);
                    }
                }

                var iban = CommonHelper.ExtractData(input, "AccountNumber");
                if (string.IsNullOrEmpty(iban) || iban.Length != 24 || iban.Any(char.IsLetter))
                {
                    message = await requestManager.GetThirdPartyResultMessages("Ahkam", "3");
                    throw new MediatorException(message.FaMessage, 3);
                }

                dispatcherMessage.SetExtraValue($"REQUEST-{dispatcherMessage.GetMediatorName()}", input);
                dispatcherMessage.SetExtraValue("ApiName", CommonHelper.ExtractApiName(dispatcherMessage.RequestResponse.RequestUrl).ToSafeString());
                dispatcherMessage.SecondaryBodyBytes = body.ConvertToBytes();
                dispatcherMessage.RequestResponse.IncomingHttpRequestBody = builder != null ? body + builder.ToString() : body;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}