using System;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using Mediator.In.Core.InquiryLoanFileNumber.Models;

namespace Mediator.In.Core.InquiryLoanFileNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.GetExtraValue<string>("GetTransactionCodeFromTransactionIdEndPointResponse");
                var esbResponseModel = response.JsonDeserialize<EsbResponseModel>();
                if (!esbResponseModel.IsSuccess)
                {
                    dispatcherMessage.EndPointResponse = esbResponseModel.ToJson();
                    return;
                }
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(dispatcherMessage, esbResponseModel.TransactionCode);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                dynamic deserializeResponse = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<CoreResponseModel>());

                if (deserializeResponse is CoreResponseModel responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.InquiryLoanFileNumberVO.RsCode);
                    if (message.RsCode == 1)
                    {
                        var transactionCode = dispatcherMessage.GetExtraValue<string>("CoreTransactionCode");
                        var resultData = new ResultData
                        {
                            FileNumber = responseModel.InquiryLoanFileNumberVO.FileNumber,
                            TransactionNumber = transactionCode
                        };
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, resultData);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(responseModel.InquiryLoanFileNumberVO.ErrorMessage))
                        {
                            message.FaMessage = responseModel.InquiryLoanFileNumberVO.ErrorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                }
                else
                {
                    var generalResponse = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalResponse?.rsCode);
                    if (!string.IsNullOrEmpty(generalResponse?.errorMessage))
                    {
                        message.FaMessage = generalResponse.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }

        #region PrivateMethods
        private string GenerateXmlRequest(DispatcherMessage dispatcherMessage, string transactionNumber)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                         <list version=""2"">
                             <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                 <usecase name=""inquiry-loanFile-number"">
                                     <parameter key=""transactionNumber"" value=""{transactionNumber}""/>
                                 </usecase>
                             </usecases>
                         </list>";
        }
        #endregion
    }
}
