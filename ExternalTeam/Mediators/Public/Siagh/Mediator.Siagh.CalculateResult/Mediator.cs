using Mediator.Siagh.CalculateResult.Enums;
using Mediator.Siagh.CalculateResult.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.Siagh.CalculateResult
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            Message message;
            var isEncrypted = dispatcherMessage.GetExtraValue<bool>("IsEncrypted");
            try
            {
                HttpStatusCode statusCode;
                string endPointResponse = string.Empty;
                var stringStatusCode = dispatcherMessage.GetExtraValue<string>("HttpStatusCode");

                if (string.IsNullOrWhiteSpace(stringStatusCode))
                {
                    endPointResponse = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                    statusCode = dispatcherMessage.StatusCode;
                }
                else
                    statusCode = (HttpStatusCode)Enum.Parse(typeof(HttpStatusCode), stringStatusCode);

                var inputRequest = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                var apiName = dispatcherMessage.GetExtraValue<string>("ApiName");

                if (isEncrypted)
                {
                    if (statusCode == HttpStatusCode.OK)
                    {
                        var api = CommonHelper.ExtractApiName(apiName);
                        message = await requestManager.GetResultMessageByRsCode(0);
                        endPointResponse = api switch
                        {
                            ApiName.Inquiry => dispatcherMessage.EndPointResponse,
                            ApiName.Block => CreateBlockUnblockResult(dispatcherMessage, "ﻣﺴﺪودي ﺣﺴﺎب ﺑﺎ ﻣﺒﻠﻎ ﺗﻌﯿﯿﻦ ﺷﺪه", inputRequest),
                            ApiName.UnBlock => CreateBlockUnblockResult(dispatcherMessage, "ابطال مسدودی حساب", inputRequest),
                            _ => throw new MediatorException(message.FaMessage, 0)
                        };
                    }
                    else
                        endPointResponse = dispatcherMessage.EndPointResponse;

                    var signMessage = EncryptionHelper.SignMessage(endPointResponse, dispatcherMessage.ApiOptions["Ex-Siagh-PrivateKey"].ToString(), logger);
                    if (signMessage == null)
                        throw new MediatorException("ProblemInSignData", 0);

                    var encMessage = EncryptionHelper.EncryptMessage(signMessage, dispatcherMessage.ApiOptions["Ex-Siagh-PublicKey"].ToString(), logger);
                    if (encMessage == null)
                        throw new MediatorException("ProblemInEncData", 0);

                    endPointResponse = encMessage.ToSafeJson();
                }

                dispatcherMessage.StatusCode = statusCode;
                dispatcherMessage.EndPointResponse = endPointResponse;
                dispatcherMessage.ContentType = "application/json";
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

        #region PrivateMethods               

        private static string CreateBlockUnblockResult(DispatcherMessage dispatcherMessage, string text, string inputRequest)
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