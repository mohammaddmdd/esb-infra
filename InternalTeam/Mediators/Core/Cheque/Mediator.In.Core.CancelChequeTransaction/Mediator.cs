using Mediator.In.Core.CancelChequeTransaction.Models;
using Mediator.In.Core.CancelChequeTransaction.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text.Json;
using System;
using System.Threading.Tasks;
using Mediator.In.Core.CancelChequeTransaction.Helpers;
using Mediator.In.Core.CancelChequeTransaction.Models.ExtraInfoModels;
using System.Text;
using System.Web;

namespace Mediator.In.Core.CancelChequeTransaction
{
    /// <summary>
    /// ESBDGT-304 , ESBDGT-845 , ESBDGT-909
    /// سرویس ابطال تراکنش واگذاری و وصول چک بانکی / رمزدار
    /// Successful Conditions : message.RsCode == RsCodeTypes.SuccessResult
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var HasExtraInfoHeader = dispatcherMessage.RequestHeaders.TryGetValue(ConstVariables.RequestExtraInfoHeader, out var ExtraInfoHeader);
                var clientId = dispatcherMessage.ApiOptions[Settings.ClientId];
                var clientName = dispatcherMessage.ApiOptions[Settings.ClientName];

                Dictionary<string, string> extraInfosValues = new Dictionary<string, string>();
                if (HasExtraInfoHeader)
                {
                    extraInfosValues = JsonSerializer.Deserialize<Dictionary<string, string>>(ExtraInfoHeader?.FirstOrDefault());
                    extraInfosValues.AddOnNotNullWithStringComparison(ConstVariables.ClientId, clientId, StringComparison.OrdinalIgnoreCase);
                    extraInfosValues.AddOnNotNullWithStringComparison(ConstVariables.ClientName, clientName, StringComparison.OrdinalIgnoreCase);
                    var extraInfoJson = CreateExtraInfoHeader(extraInfosValues);
                    logger.LogInformation($"**EXTRA INFO HEADER: {extraInfoJson}");
                    var requestHeaders = new Dictionary<string, string>
                     {
                         { ConstVariables.ExtraInfoHeader,HttpUtility.UrlEncode( extraInfoJson,Encoding.UTF8)}

                     };
                    HeaderHelpers.AddHeaders(dispatcherMessage, requestHeaders);

                }


                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(inputRequest,
                dispatcherMessage.ApiOptions[Settings.Username],
                dispatcherMessage.ApiOptions[Settings.Password],
                dispatcherMessage.ApiOptions[Settings.IP],
                dispatcherMessage.ApiOptions[Settings.CurrentBranch]);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse?.XmlDeserialize<GeneralVO>();

                var message = await requestManager.GetThirdPartyResultMessages(ConstVariables.SourceName, response.rsCode.ToSafeString());
                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                    message.FaMessage = string.IsNullOrEmpty(response?.errorMessage) ? message.FaMessage : response.errorMessage;

                dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        private string CreateExtraInfoHeader(Dictionary<string, string> extraInfosValue)
        {

            var extraInfoList = new List<ExtraInfo>();

            extraInfoList = extraInfosValue.Select(kv => new ExtraInfo
            {
                ExtraInfoKey = kv.Key.ToSafeString(),
                ExtraInfoValue = kv.Value.ToSafeString()

            }).ToList();

            return extraInfoList.ToSafeJson();
        }

    }
}