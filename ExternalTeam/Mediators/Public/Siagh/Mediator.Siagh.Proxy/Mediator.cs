using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Siagh.Proxy.Extensions;
using Mediator.Siagh.Proxy.Helpers;
using Newtonsoft.Json.Linq;
using Mediator.Siagh.Proxy.Enums;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Siagh.Proxy.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

//ESBEX-3733
namespace Mediator.Siagh.Proxy
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            Message message;
            StringBuilder builder = null;
            var isEncrypted = false;
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                if (string.IsNullOrWhiteSpace(body))
                {
                    logger.LogWarning("BodyNull");
                    message = await requestManager.GetThirdPartyResultMessages("Ahkam", "20");
                    throw new MediatorException(message.FaMessage, 20);
                }

                var input = JObject.Parse(body);
                var encryptedKey = CommonHelper.ExtractData(input, "encryptedKey");
                var encryptedSignedMessage = CommonHelper.ExtractData(input, "encryptedSignedMessage");

                if (!string.IsNullOrWhiteSpace(encryptedKey) && !string.IsNullOrWhiteSpace(encryptedSignedMessage))
                {
                    logger.LogInformation("Siagh proxy: UseEncryption");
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
                    logger.LogInformation($"Siagh proxy: verifySignature {VerifySignature}");
                    if (!VerifySignature)
                    {
                        logger.LogWarning("InvalidSignature");
                        message = await requestManager.GetThirdPartyResultMessages("Ahkam", "94");
                        throw new MediatorException(message.FaMessage, 94);
                    }
                }

                var iban = CommonHelper.ExtractData(input, "AccountNumber");

                if (string.IsNullOrWhiteSpace(iban) || iban.Length != 24 || iban.Any(char.IsLetter))
                {
                    logger.LogWarning("AccountNumberInvalid");
                    message = await requestManager.GetThirdPartyResultMessages("Ahkam", "3");
                    throw new MediatorException(message.FaMessage, 3);
                }

                var isPodIban = iban.IsPodIban(dispatcherMessage.ApiOptions["PodIbanPattern"]); 
                logger.LogInformation($"Siagh proxy: isPodIban {isPodIban}");
                dispatcherMessage.SetExtraValue($"REQUEST-{dispatcherMessage.GetMediatorName()}", body);

                var proxyCoreAddress = dispatcherMessage.StaticValues["Ex-SiaghProxy-CoreAddress"];
                var switchingDateTimeConfig = CommonHelper.GetConfig(dispatcherMessage, "Ex-SiaghUnblock-SwitchingDateTime");
                logger.MediatorInFlowData($"proxyCoreAddress:{proxyCoreAddress}-switchingDateTime:{switchingDateTimeConfig}");

                if (proxyCoreAddress.ToLower().Contains("lightaccountunblockcall") && !string.IsNullOrWhiteSpace(switchingDateTimeConfig))
                {
                    logger.LogInformation($"CheckProxyForRouting");
                    var unblockInputRequest = body.JsonDeserialize<UnblockInputRequest>();

                    //Organization/LetterNumber/AccountNumber blockPattern
                    var tid = $"{unblockInputRequest.Organization}/{unblockInputRequest.BlockLetterNumber}/{unblockInputRequest.AccountNumber}";
                    logger.LogInformation($"BlockTrxPattern:{tid}");

                    var blockTrxId = (await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, tid)).TrxId;

                    var getTransactionModel = await requestManager.CheckTransactionIdExistanse(blockTrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);

                    logger.LogInformation($"Siagh proxy - Transaction isExist {getTransactionModel.IsExists} in oracleDb - Response:{getTransactionModel?.Response?.ToSafeJson()}");

                    if (getTransactionModel?.Response is null || !getTransactionModel.IsExists || (DateTime.TryParse(switchingDateTimeConfig, out var switchDate) && getTransactionModel.Response.InsertDate < switchDate))
                        proxyCoreAddress = dispatcherMessage.StaticValues["Ex-SiaghProxy-AccountUnBlockUri"];
                    else
                        proxyCoreAddress = dispatcherMessage.StaticValues["Ex-SiaghProxy-LightAccountUnBlockUri"];

                    logger.LogInformation($"Siagh proxy - route to {proxyCoreAddress}");
                }



                dispatcherMessage.SetEndPoint(uri: isPodIban ? dispatcherMessage.StaticValues["Ex-SiaghProxy-PodAddress"] : proxyCoreAddress, append: true);
                dispatcherMessage.SecondaryBodyBytes = body.ConvertToBytes();
                dispatcherMessage.RequestResponse.IncomingHttpRequestBody = builder != null ? body + builder.ToString() : body;
                dispatcherMessage.ContentType = "application/json";
                SetExtraValues(dispatcherMessage, isPodIban);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            Message message;
            var isEncrypted = dispatcherMessage.GetExtraValue<bool>("IsEncrypted");
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                var apiName = dispatcherMessage.GetExtraValue<ApiName>("ApiName");

                if (isEncrypted)
                {
                    string endpointResponse = string.Empty;
                    if (dispatcherMessage.IsSuccessStatusCode)
                    {
                        var api = CommonHelper.ExtractApiName(apiName.ToString());
                        message = await requestManager.GetResultMessageByRsCode(0);
                        endpointResponse = api switch
                        {
                            ApiName.Inquiry => dispatcherMessage.EndPointResponse,
                            ApiName.Block => CreateBlockUnblockResult(dispatcherMessage, "ﻣﺴﺪودي ﺣﺴﺎب ﺑﺎ ﻣﺒﻠﻎ ﺗﻌﯿﯿﻦ ﺷﺪه", inputRequest),
                            ApiName.UnBlock => CreateBlockUnblockResult(dispatcherMessage, "ابطال مسدودی حساب", inputRequest),
                            _ => throw new MediatorException(message.FaMessage, 0)
                        };
                    }
                    else
                        endpointResponse = dispatcherMessage.EndPointResponse;

                    endpointResponse = CreateEncMsg(endpointResponse,
                        dispatcherMessage.ApiOptions["Ex-Siagh-PrivateKey"].ToString(),
                        dispatcherMessage.ApiOptions["Ex-Siagh-PublicKey"].ToString(),
                        logger);
                    dispatcherMessage.EndPointResponse = endpointResponse;
                }

                dispatcherMessage.ContentType = "application/json";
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

        #region PrivateMethods

        private void SetExtraValues(DispatcherMessage dispatcherMessage, bool isPodIban)
        {
            dispatcherMessage.SetExtraValue("ApiName", CommonHelper.ExtractApiName(dispatcherMessage.RequestResponse.RequestUrl));
            dispatcherMessage.SetExtraValue("IsPod", isPodIban);
        }

        private string CreateBlockUnblockResult(DispatcherMessage dispatcherMessage, string text, string inputRequest)
        {
            var bankName = dispatcherMessage.ApiOptions["ExAhkamBankName"];
            var jObject = JObject.Parse(inputRequest);
            jObject.Add("Confirmation", string.Format("{1} طبق مشخصات امضا شده، در بانک / موسسه {0} اعمال گردید", bankName, text));
            return jObject.ToString();
        }

        private string CreateEncMsg(string body, string privateKey, string publicKey, ILogger logger)
        {
            var signMessage = EncryptionHelper.SignMessage(body, privateKey, logger);
            if (signMessage == null)
                throw new MediatorException("ProblemInSignData", 0);

            var encMessage = EncryptionHelper.EncryptMessage(signMessage, publicKey, logger);
            if (encMessage == null)
                throw new MediatorException("ProblemInEncData", 0);

            return encMessage.ToSafeJson();
        }

        #endregion
    }
}