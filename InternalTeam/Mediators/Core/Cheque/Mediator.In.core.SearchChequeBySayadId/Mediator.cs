using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Threading.Tasks;
using Mediator.In.core.SearchChequeBySayadId.Models;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.core.SearchChequeBySayadId
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list>
                 <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                 <usecase name=""search-cheque-light"" subsystem=""deposit"" pattern=""search-cheque-light.txt"">
                 <request no=""1""></request>
                 <request no=""2"">
                 <parameter type=""constant"" key=""sayadSerialNumber"" value=""{requestItem.SayadId}""/>
                 </request>
                 </usecase>
                 </usecases>
                </list>";
                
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
                .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ChequeSearchLightVO>());
           
                if (deserializedResult is ChequeSearchLightVO responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel?.RsCode);
                    if (message.RsCode == 1)
                        dispatcherMessage.EndPointResponse = CreateSuccessResult(responseModel, message);
                    else
                        dispatcherMessage.EndPointResponse = CreateFailedResult(responseModel?.ErrorMessage ?? message.FaMessage, message.RsCode);
                }
                else
                {
                    var model = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model?.rsCode);
                    dispatcherMessage.EndPointResponse = CreateFailedResult(string.IsNullOrWhiteSpace(model.errorMessage) ? message.FaMessage : model.errorMessage, message.RsCode);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("outfowExc", ex);
                throw new MediatorException("outfowExc", 0);
            }
        }

        public string CreateSuccessResult(ChequeSearchLightVO chequeList, Message message)
        {
            return new ResultModel
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData =  new Result()
                {
                    ChequeNumber = chequeList.ChequeNumber,
                    ChequeState = chequeList.ChequeState,
                    CommittedDepositNumber = chequeList.CommitedChequeDeposit,
                    StateCode = chequeList.CodeState 
                }
            }.ToJson();
        }
        private string CreateFailedResult(string message, int rsCode)
        {
            return new ResultModel
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message
            }.ToJson();
        }
    }
}




