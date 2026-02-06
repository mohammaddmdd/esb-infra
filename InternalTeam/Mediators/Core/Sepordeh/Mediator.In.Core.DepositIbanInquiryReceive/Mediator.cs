using Mediator.In.Core.DepositIbanInquiryReceive.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.DepositIbanInquiryReceive
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var ExternalInquiryIbanRequest = dispatcherMessage.GetExtraValue<string>("InquiryIbanRequest");
            try
            {
                var requestModel = string.IsNullOrEmpty(ExternalInquiryIbanRequest) ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>() : ExternalInquiryIbanRequest.JsonDeserialize<RequestModel>();
                dispatcherMessage.SetExtraValue("iban", requestModel.Iban);

                GenerateXmlRequest(dispatcherMessage, requestModel);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException ex)
            {

                if (string.IsNullOrWhiteSpace(ExternalInquiryIbanRequest))
                    throw;
                else
                    logger.LogWarning(ex, ex.Message);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                if (string.IsNullOrWhiteSpace(ExternalInquiryIbanRequest))
                    throw new MediatorException(ex.Message, 0);
                else
                    dispatcherMessage.IsPreMediationStep = true;

            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            var endpointResponse = string.Empty;
            if (dispatcherMessage.IsSuccessStatusCode)
            {
                try
                {
                    dynamic deserializedResult = null;
                     
                    await Policy<dynamic>
                   .Handle<InvalidOperationException>()
                   .FallbackAsync(async (cancellationToken) =>
                       await Policy<dynamic>
                           .Handle<InvalidOperationException>()
                           .FallbackAsync(async (secondCancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                           .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<Message04ServiceReturnVO>()))
                   .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());


                    if (deserializedResult is ResponseModel responseModel)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel?.RsCode);
                        var iban = dispatcherMessage.GetExtraValue<string>("iban");
                        if (message.RsCode == 1)
                        {
                            endpointResponse = ResultModel.Set(message, iban, responseModel);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(responseModel?.ErrorMessage))
                                message.FaMessage = responseModel?.ErrorMessage;
                            endpointResponse = ResultModel.Set(message);
                            dispatcherMessage.SetExtraValue("AccountStatus", responseModel.AccountStatus);
                            dispatcherMessage.SetExtraValue("PaymentCode", responseModel.PaymentCode);
                            dispatcherMessage.SetExtraValue("PaymentCodeValid", responseModel.PaymentCodeValid);
                        }

                    }
                    else if(deserializedResult is Message04ServiceReturnVO message04ServiceReturnVO)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", message04ServiceReturnVO?.RsCode);
                        var iban = dispatcherMessage.GetExtraValue<string>("iban");
                        if (message.RsCode == 1)
                        {
                            endpointResponse = ResultModel.Set(message, iban,null, message04ServiceReturnVO);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(message04ServiceReturnVO?.ErrorMessage))
                                message.FaMessage = message04ServiceReturnVO?.ErrorMessage;
                            endpointResponse = ResultModel.Set(message);
                            dispatcherMessage.SetExtraValue("AccountStatus", message04ServiceReturnVO.AccountStatus);
                            dispatcherMessage.SetExtraValue("PaymentCode", message04ServiceReturnVO.PaymentCode);
                            dispatcherMessage.SetExtraValue("PaymentCodeValid", message04ServiceReturnVO.PaymentCodeValid);

                        }
                    }
                    else
                    {
                        var result = deserializedResult as GeneralVO;
                        var message = await requestManager.GetThirdPartyResultMessages("Core", result?.rsCode);
                        if (!string.IsNullOrEmpty(result?.errorMessage))
                            message.FaMessage = result?.errorMessage;
                        endpointResponse = ResultModel.Set(message);

                    }


                }
                catch (Exception ex)
                {
                    logger.MediatorOutFlowCatch("outfowExc", ex);
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.GetExtraValue<string>("InquiryIbanRequest")))
                        throw new MediatorException("outfowExc", 0);
                }
            }

            dispatcherMessage.SetExtraValue("InquiryIbanResponse", endpointResponse);
            dispatcherMessage.EndPointResponse = endpointResponse;

            dispatcherMessage.ContentType = "application/json";
        }
        #region PrivateMethods
        private static void GenerateXmlRequest(DispatcherMessage dispatcherMessage, RequestModel requestItem)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list>
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
              basedir=""/resources/service_patterns"">
        <usecase usePattern=""true"" pattern=""deposit-iban-inquiry-receive.txt"" subsystem=""deposit""
                 name=""deposit-iban-inquiry-receive"">
            <request no=""1"">
                <parameter key=""iban"" value=""{requestItem.Iban}"" type=""constant""/>
                <parameter key=""paymentCode"" value=""{requestItem.PaymentCode}"" type=""constant""/>
            </request>
        </usecase>
    </usecases>
</list>";
        }

        #endregion

    }
}
