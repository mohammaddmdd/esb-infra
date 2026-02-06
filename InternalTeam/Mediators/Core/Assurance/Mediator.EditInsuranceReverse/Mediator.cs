using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;

namespace Mediator.EditInsuranceReverse
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                requestModel.Serial = requestModel.Serial.Trim();

                string accessToken = string.Empty;
                if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                {
                    accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
                    dispatcherMessage.SetExtraValue("AccessToken", accessToken);
                    logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
                }

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""cancel-edit-insurance"">
                                    <parameter key=""serial"" value=""{requestModel.Serial}""/>
                                </usecase> 
                            </usecases>
                            </list>";

                dispatcherMessage.SetExtraValue("Serial", requestModel.Serial);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var endPointResponse = dispatcherMessage.EndPointResponse;
            IResult result;
            try
            {
                var model = await endPointResponse.XmlDeserialize<GeneralVO>();
                var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                if (message.RsCode == 1)
                    result = SuccessResult.Set(message, model.transactionCode);
                else
                {
                    message.FaMessage = model.errorMessage;
                    result = FailedResult.Set(message);
                }
                var accessToken = dispatcherMessage.GetExtraValue<string>("AccessToken");

                var transactionObj = new AssuranceEditTransaction
                {
                    TransactionCode = model.transactionCode,
                    Message = string.IsNullOrEmpty(model.errorMessage) ? message.FaMessage : model.errorMessage,
                    ErrorCode = model?.rsCode,
                    IsSuccess = message.RsCode == 1,
                    MetaData = string.IsNullOrEmpty(accessToken) ? null : new
                    {
                        AccessToken = accessToken
                    }.ToJson()
                };
                var transaction = new Transaction<AssuranceEditTransaction>(null, dispatcherMessage.ClientId, transactionObj, TransactionKind.AssuranceEditReverse)
                {
                    RsCode = message.RsCode,
                    ExtraData = dispatcherMessage.GetExtraValue<string>("Serial")
                };
                dispatcherMessage.Transactions.Add(transaction);

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                throw new MediatorException(message.FaMessage, message.RsCode);
            }
            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
