using Mediator.In.Core.IssuableChequeIssuance.Helpers;
using Mediator.In.Core.IssuableChequeIssuance.Models;
using Mediator.In.Core.IssuableChequeIssuance.Models.ExtraInfoModels;
using Mediator.In.Core.IssuableChequeIssuance.Models.OutputRequestModel;
using Mediator.In.Core.IssuableChequeIssuance.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Text.Json;
using System.Web;

namespace Mediator.In.Core.IssuableChequeIssuance
{
    /// <summary>
    /// ESBDGT 210 ESBDGT-848 ,ESBDGT-910
    /// سرویس درخواست صدور چک بانکی
    /// Successful Conditions : response.rsCode=chq_1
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


                if (!inputRequest.HasAnyAcquireInfos())
                    throw new MediatorException(ConstVariables.RequiredParameterError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.RequiredParameterIsNotEntered, ConstVariables.PropertyAcquireInfos, ConstVariables.PropertyAcquireInfos, null));

                CoreRequestSetting coreRequestSetting = CoreRequestSetting.Create(dispatcherMessage);
                var OutputAcquireInfos = inputRequest.AcquireInfos.Select(OutputAcquireInfo.Create).ToList().ToSafeJson().ReplaceRegex(ConstVariables.DoubleQuoteChar, ConstVariables.SingleQuoteChar, logger);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(inputRequest, OutputAcquireInfos, coreRequestSetting);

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
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();

                var message = await requestManager.GetThirdPartyResultMessages("Core", response.rsCode.ToSafeString());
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
   
        private string CreateExtraInfoHeader(Dictionary<string,string> extraInfosValue)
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
