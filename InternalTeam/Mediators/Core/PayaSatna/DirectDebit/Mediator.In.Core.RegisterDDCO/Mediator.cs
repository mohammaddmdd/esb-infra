using Mediator.In.Core.RegisterDDCO.Models;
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

namespace Mediator.In.Core.RegisterDDCO
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = await GenerateXmlRequest(dispatcherMessage, requestModel);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<RegisterDDCOServiceVO>());

                if (deserializedResult is RegisterDDCOServiceVO responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(responseModel.ErrorMessage))
                        {
                            message.FaMessage = responseModel.ErrorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                }
                else
                {
                    var model = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model?.rsCode);
                    if (!string.IsNullOrEmpty(model?.errorMessage))
                    {
                        message.FaMessage = model?.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        #region Private Methods
        private async Task<string> GenerateXmlRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var transaction = await dispatcherMessage.GetTransactionIdVer02();

            if (!transaction.IsSuccess)
            {
                throw new MediatorException("Check input TrxId or BTM", transaction.RsCode);
            }

            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""register-ddco"" transactionId=""{transaction.TransactionId}"">
                                <parameter key=""mandateRequestId"" value=""{requestModel.MandateRequestId}"" type=""constant""/>
                                <parameter key=""purposeCode"" value=""{requestModel.PurposeCode}"" type=""constant""/>
                                <parameter key=""preNotificationDate"" value=""{requestModel.PreNotificationDate}"" type=""constant""/>
                                <parameter key=""preNotificationId"" value=""{requestModel.PreNotificationId}"" type=""constant""/>
                                <parameter key=""additionalInformation"" value=""{requestModel.AdditionalInformation}"" type=""constant""/>
                                <parameter key=""transferMoneyBillNumber"" value=""{requestModel.TransferMoneyBillNumber}"" type=""constant""/>
                                <parameter key=""amount"" value=""{requestModel.Amount}"" type=""constant""/>
                                <parameter key=""requestCollectionDate"" value=""{requestModel.RequestCollectionDate}"" type=""constant""/>
                            </usecase>
                        </usecases>
                    </list>";
        }
        #endregion
    }
}
