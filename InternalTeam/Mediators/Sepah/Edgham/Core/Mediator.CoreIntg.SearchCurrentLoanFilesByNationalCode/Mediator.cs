using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Polly;
using System;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.CoreIntg.SearchCurrentLoanFilesByNationalCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            RequestModel requestItem = null;
            try
            {
                requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            }
            catch (Exception)
            {
                logger.MediatorInFlowData("input data is wrong");
                dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1038));
            }
            if (requestItem != null)
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                        <usecase name=""search-current-loanFiles-by-nationalCode"">
                                            <parameter key=""nationalCode"" value=""{requestItem.NationalCode}""/>
                                            <parameter key=""customerType"" value=""{requestItem.CustomerType}""/>
                                        </usecase>
                                    </usecases>
                                </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
            {
                if (HttpStatusCode.RequestTimeout == dispatcherMessage.StatusCode)
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Time Out inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(804));
                }
                else
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Not Success inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(805));
                }
            }
            else
            {
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CustomerLoanFileReturnVO>());

                if (serializedResult is CustomerLoanFileReturnVO castModel)
                {
                    var rsCode = await requestManager.MapRSCodeCoreToEdgham(ValidRsCode(castModel?.RsCode));

                    dispatcherMessage.EndPointResponse = new
                    {                        
                        IsSuccess = rsCode == 1,
                        Message=rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : castModel.ErrorMessage,
                        RsCode = rsCode,
                        ResultData = castModel.CustomerLoanFilesInfo.CustomerLoanFileInfoVO
                    }.ToJson();
                }
                else
                {
                    var generalModel = serializedResult as GeneralVO;
                    var rsCode = await requestManager.MapRSCodeCoreToEdgham(ValidRsCode(generalModel?.rsCode));
                    dispatcherMessage.EndPointResponse = new
                    {                        
                        IsSuccess = rsCode == 1,
                        Message = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : generalModel.errorMessage,
                        RsCode = rsCode
                    }.ToJson();
                }
                dispatcherMessage.ContentType = "application/json";
            }
        }

        private string ValidRsCode(string rsCode)
        {
            string result = string.Empty;
            if ((new string[] { "LO_01", "LO_517" }).Contains(rsCode))
                result = rsCode;
            return result;
        }
        private void CreateFailedResponse(DispatcherMessage dispatcherMessage, Message message)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = 0,
            }.ToJson();
            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
