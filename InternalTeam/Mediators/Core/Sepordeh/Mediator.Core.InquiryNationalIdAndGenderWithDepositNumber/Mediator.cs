using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Core.InquiryNationalIdAndGenderWithDepositNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = requestContent.JsonDeserialize<RequestModel>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list version=""2"">
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                       <usecase name=""view-deposit-customer-info"">
                         <parameter key=""depositNumberOrIban"" value=""{requestItem.DepositNumberOrIban}"" type=""constant""/>
                      </usecase>
                     </usecases>
                </list>";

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
            dynamic deserializedResult = null;

            await Policy<dynamic>
                   .Handle<InvalidOperationException>()
                   .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                   .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<DepositCustomersInfoVO>());

            string endpointResponse;
            if (deserializedResult is DepositCustomersInfoVO)
            {
                var result = deserializedResult as DepositCustomersInfoVO;
                var message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);
                if (result.RsCode.ToLower() == "de_01")
                    endpointResponse = SetSuccessfulResult(message.FaMessage, message.RsCode, result.DepositCustomerInfoList);
                else
                    endpointResponse = SetUnsuccessfulResult(result.ErrorMessage, message.RsCode);
            }
            else
            {
                var result = deserializedResult as GeneralVO;
                var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                endpointResponse = SetUnsuccessfulResult(result.errorMessage, message.RsCode);
            }
            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";
        }

        private string SetSuccessfulResult(string message, int rsCode, DepositCustomerInfoList depositCustomerInfoList)
        {

            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                ResultData = depositCustomerInfoList?.DepositCustomerInfoVO?.Select(x => new
                {
                    x.CustomerNumber,
                    x.FullName,
                    x.Gender,
                    x.NationalCode
                })
            }.ToJson();

        }
        private string SetUnsuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message
            }.ToJson();

        }
    }
}
