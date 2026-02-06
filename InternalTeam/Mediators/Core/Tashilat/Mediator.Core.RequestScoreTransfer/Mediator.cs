using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Core.RequestScoreTransfer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContent.JsonDeserialize<RequestModel>();
                IsBadRequest(requestItem);
                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
<usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
<usecase name= ""transfer-score-request"">
<parameter key=""rate"" value=""{requestItem.EqualityFactor}""/>
<parameter key=""bonusRate"" value=""{requestItem.BonusRate}""/>
<parameter key=""currency"" value=""{requestItem.SwiftCode}""/>
<parameter key=""srcDepositNumber"" value=""{requestItem.SourceDepositNumber}""/>
<parameter key=""destDepositNumber"" value=""{requestItem.DestinationDepositNumber}""/>
<parameter key=""transferAmount"" value=""{requestItem.TransferAmount}""/>
<parameter key=""description"" value=""{requestItem.Description}""/>
<parameter key=""loanTypeCode"" value=""{requestItem.LoanTypeCode}""/>
<parameter key=""esCode"" value=""{requestItem.EsCode}""/>
<parameter key=""requesterType"" value=""{requestItem.RequesterType}""/>
<parameter key=""paymentType"" value=""{requestItem.PaymentType}""/>
<parameter key=""branchCode"" value=""{requestItem.BranchCode}""/>
<parameter key=""transferForLoan"" value=""{requestItem.TransForLoan}""/>
<parameter key=""transferDuration"" value=""{requestItem.TransferDuration}""/>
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
                throw new MediatorException("ExceptionInFlow", 0);
            }
        }

        private void IsBadRequest(RequestModel requestItem)
        {
            if (!string.IsNullOrEmpty(requestItem.RequesterType) && !Enum.IsDefined(typeof(RequesterType), requestItem.RequesterType))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "RequesterType" } });
            
            if (requestItem.TransForLoan != null && requestItem.TransForLoan == true)
            {
                if (requestItem.TransferDuration == null)
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "TransferDuration" } });
               
                if (string.IsNullOrEmpty(requestItem.PaymentType) || !Enum.IsDefined(typeof(PaymentType), requestItem.PaymentType))
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "PaymentType" } });
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializationResult = null;

                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializationResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializationResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<TransferScoreRequestVO>());

                string endpointResponse;

                if (deserializationResult is TransferScoreRequestVO result)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);

                    endpointResponse = message.RsCode == 1 ?
                        SetSuccessfulResult(message, result.Identifier) :
                        SetUnsuccessfulResult(message, result.ErrorMessage);
                }
                else
                {
                    var model = deserializationResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    endpointResponse = SetUnsuccessfulResult(message, model.errorMessage);
                }

                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("ExceptionOutFlow", 0);
            }
        }

        private string SetSuccessfulResult(Message message, string identifier)
        {
            return new
            {
                IsSuccess = true,
                Message = message.FaMessage,
                message.RsCode,
                Identifier = identifier
            }.ToJson();
        }

        private string SetUnsuccessfulResult(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                Message = errorMessage,
                message.RsCode
            }.ToJson();
        }
    }

    enum RequesterType
    {
        LEGAL,
        REAL
    }

    enum PaymentType
    {
        ALL_IN_ONE_STEP,
        GRADUAL,
        INSTALLMENT
    }
}
