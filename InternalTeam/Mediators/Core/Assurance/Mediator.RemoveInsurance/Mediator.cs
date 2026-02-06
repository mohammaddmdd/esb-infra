using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;

namespace Mediator.RemoveInsurance
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = requestContent.JsonDeserialize<RemoveInsuranceRequest>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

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
                                         <usecase name=""remove-insurance"">
                                         <parameter key=""serial"" value=""{requestItem.Serial}""/>
                                         </usecase>
                                         </usecases>
                                        </list>";
                dispatcherMessage.SetExtraValue("Serial", requestItem.Serial);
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
            try
            {
                var result = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                string resultMessage;
                if (message.RsCode == 1)
                {
                    resultMessage = new
                    {
                        RsCode = message.RsCode,
                        Message = message.FaMessage,
                        IsSuccess = true,
                        ResultData = new
                        {
                            TransactionCode = result.transactionCode
                        }
                    }.ToJson();
                }
                else
                {
                    resultMessage = new
                    {
                        message.RsCode,
                        Message = result.errorMessage,
                        IsSuccess = false
                    }.ToJson();
                }
                var accessToken = dispatcherMessage.GetExtraValue<string>("AccessToken");

                var transactionObj = new AssuranceTransaction
                {
                    TransactionCode = result.transactionCode,
                    Message = string.IsNullOrEmpty(result.errorMessage) ? message.FaMessage : result.errorMessage,
                    ErrorCode = result?.rsCode,
                    IsSuccess = message.RsCode == 1,
                    MetaData = string.IsNullOrEmpty(accessToken) ? null : new
                    {
                        AccessToken = accessToken
                    }.ToJson()
                };
                var transaction = new Transaction<AssuranceTransaction>(null, dispatcherMessage.ClientId, transactionObj, TransactionKind.AssuranceReverse)
                {
                    RsCode = message.RsCode,
                    ExtraData = dispatcherMessage.GetExtraValue<string>("Serial")
                };
                dispatcherMessage.Transactions.Add(transaction);

                dispatcherMessage.EndPointResponse = resultMessage;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
