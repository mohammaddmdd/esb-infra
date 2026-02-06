using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Core.CalculateLifeInsuranceAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                ValidateRequest(requestModel);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(requestModel, dispatcherMessage);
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

        private void ValidateRequest(RequestModel requestModel)
        {
            if (string.IsNullOrEmpty(requestModel.Amount))
                throw new MediatorException("Invalid Amount", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "Amount" } });

            if (string.IsNullOrEmpty(requestModel.Duration))
                throw new MediatorException("Invalid Duration", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "Duration" } });

            if (requestModel.Duration.Any(char.IsLetter))
                throw new MediatorException("Invalid Duration", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "Duration" } });

            if (!string.IsNullOrEmpty(requestModel.BreakPeriod) && requestModel.BreakPeriod.Any(char.IsLetter))
                throw new MediatorException("Invalid BreakPeriod", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "BreakPeriod" } });

            if (!string.IsNullOrEmpty(requestModel.Section) && requestModel.Section.Any(char.IsLetter))
                throw new MediatorException("Invalid Section", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "Section" } });

            if (!string.IsNullOrEmpty(requestModel.InstallmentPeriod) && requestModel.InstallmentPeriod.Any(char.IsLetter))
                throw new MediatorException("Invalid InstallmentPeriod", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "InstallmentPeriod" } });

            if (!string.IsNullOrEmpty(requestModel.InstallmentCount) && requestModel.InstallmentCount.Any(char.IsLetter))
                throw new MediatorException("Invalid InstallmentCount", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "InstallmentCount" } });

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializationResult = null;

                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializationResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializationResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<LifeInsuranceAmountReturnVO>());

                string endpointResponse;

                if (deserializationResult is LifeInsuranceAmountReturnVO result)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);

                    endpointResponse = message.RsCode == 1 ?
                        SetSuccessfulResult(message, result.Amount) :
                        SetErrorResult(message, result.ErrorMessage);
                }
                else
                {
                    var model = deserializationResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    endpointResponse = SetErrorResult(message, model.errorMessage);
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

        private string SetSuccessfulResult(Message message, string amount)
        {
            return new
            {
                IsSuccess = true,
                Message = message.FaMessage,
                message.RsCode,
                ResultData = new
                {
                    Amount = amount
                }
            }.ToJson();
        }

        private string SetErrorResult(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                Message = errorMessage,
                message.RsCode
            }.ToJson();
        }

        private string GenerateXmlRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list version=""2"">
                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                <usecase name= ""calculate-life-insurance-amount"">
                <parameter key=""loanTypeCode"" value=""{requestModel.LoanTypeCode}""/>
                <parameter key=""amount"" value=""{requestModel.Amount}""/>
                <parameter key=""duration"" value=""{requestModel.Duration}""/>
                <parameter key=""lifeInsuranceCompanyCode"" value=""{requestModel.LifeInsuranceCompanyCode}""/>
                <parameter key=""customerNumber"" value=""{requestModel.CustomerNumber}""/>
                <parameter key=""economicalSectionCode"" value=""{requestModel.EconomicalSectionCode}""/>
                {AddOptionalTags(requestModel)}
                </usecase>
                </usecases>
                </list>";
        }

        private string AddOptionalTags(RequestModel requestModel)
        {
            var xmlRequest = new StringBuilder();
            if (requestModel.BreakPeriod != null)
                xmlRequest.Append($@"<parameter key=""breakPeriod"" value=""{requestModel.BreakPeriod}""/>");

            if (requestModel.SecondaryType != null)
                xmlRequest.Append($@"<parameter key=""secondaryType"" value=""{requestModel.SecondaryType}""/>");

            if (requestModel.Section != null)
                xmlRequest.Append($@"<parameter key=""section"" value=""{requestModel.Section}""/>");

            if (requestModel.InstallmentPeriod != null)
                xmlRequest.Append($@"<parameter key=""installmentPeriod"" value=""{requestModel.InstallmentPeriod}""/>");

            if (requestModel.InstallmentCount != null)
                xmlRequest.Append($@"<parameter key=""installmentCount"" value=""{requestModel.InstallmentCount}""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.GrantConditionTitle))
                xmlRequest.Append($@"<parameter key=""grantConditionTitle"" value=""{requestModel.GrantConditionTitle}""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.Currency))
                xmlRequest.Append($@"<parameter key=""currency"" value=""{requestModel.Currency}""/>");

            if (!string.IsNullOrWhiteSpace(requestModel.BreakPeriodToMonth))
                xmlRequest.Append($@"<parameter key=""breakPeriodToMonth"" value=""{requestModel.BreakPeriodToMonth}""/>");

            return xmlRequest.ToString();
        }
    }
}
