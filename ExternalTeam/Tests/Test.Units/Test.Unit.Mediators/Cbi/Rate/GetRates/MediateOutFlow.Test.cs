using System.Collections.Generic;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Shared;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Models;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Builders.ResponseModelBuilder;
using Mediator.Ex.Rate.GetRates.Models;
using Xunit;
using Test.Unit.Shared.Helpers;
using System;
using System.Linq;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Test.Unit.Mediators.Cbi.Rate.GetRates
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Rate.GetRates.Mediator>
    {
        private ResponseModelBuilder responseModelBuilder;

        public MediateOutFlow()
        {
            DispatcherMessage.ApiOptions.Add(GetRatesTestConst.ArzRateErrors, "InvalidPersianDate,InvalidDate,RateIsntExist");
            responseModelBuilder = new ResponseModelBuilder();
        }

        #region InvalidTheories

        [Fact]
        public async Task MediateOutFlow_NullResponseModel_FailedResult()
        {
            try
            {
                var expectedResponse = string.Empty;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                var expectedMessage = await RequestManager.GetResultMessageByRsCode((int)GetRatesTestRsCodeType.InvalidServerResponse);
                Assert.Equal(GetRatesTestConst.ApplicationJson, DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                Assert.Equal(actual.RsCode, expectedMessage.RsCode);
                Assert.Equal(actual.Message, expectedMessage.FaMessage);
            }
        }
        [Fact]
        public void MediateOutFlow_InvalidCredentialFailedResponseModel_FailedResult() => ExecuteInvalidTheory(responseModelBuilder.InvalidCredentialFailedResponse);

        [Fact]
        public void MediateOutFlow_InvalidRequestFailedResponseModel_FailedResult() => ExecuteInvalidTheory(responseModelBuilder.InvalidRequestFailedResponse);

        [Fact]
        public void MediateOutFlow_InvalidPersianDateFailedResponseModel_FailedResult() => ExecuteInvalidTheory(responseModelBuilder.InvalidPersianDateFailedResponse);

        [Fact]
        public void MediateOutFlow_InvalidDateFailedResponseModel_FailedResult() => ExecuteInvalidTheory(responseModelBuilder.InvalidDateFailedResponse);
        #endregion

        #region ValidTheories

        [Fact]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";

            var expectedResponse = responseModelBuilder.SuccessResponse;

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = expectedResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await RequestManager.GetResultMessageByRsCode((int)GetRatesTestRsCodeType.SuccessResult);
            var rates = expectedResponse.Rates.Select(rate => ResultDataCurrencyRateDTOTest.Set(rate)).ToList();
            var expectedResultData = GetRatesResultDataTest.Set(rates);
            var expectedResult = ResultTest.Set(message, expectedResultData, null);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
        }

        #endregion

        #region PrivateMethods
        private async Task<(Message, List<ErrorItem>)> GenerateError(ResponseTest response)
        {
            if (response == null || response.IsOK)
                return (null, null);
            Message message;

            var mappedMessage = await RequestManager.GetThirdPartyResultMessages(GetRatesTestConst.RateResourceName, response.Error);
            var arzRateErrors = DispatcherMessage.ApiOptions[GetRatesTestConst.ArzRateErrors].Split(",").ToList();
            if (arzRateErrors != null && arzRateErrors.Any() && arzRateErrors.Any(x => string.Equals(x, response.Error, StringComparison.OrdinalIgnoreCase)))
            {
                string paramName = null;
                message = await RequestManager.GetResultMessageByRsCode((int)GetRatesTestRsCodeType.WrongInputParameters);
                if (response.Error.Contains(GetRatesTestConst.Date, StringComparison.OrdinalIgnoreCase))
                {
                    if (response.Error.Contains(GetRatesTestConst.PersianDate, StringComparison.OrdinalIgnoreCase))
                        paramName = nameof(InputRequest.PersianDate);
                    else
                        paramName = nameof(InputRequest.Date);
                }
                var errorList = new List<ErrorItem>()
                   {
                       new ErrorItem
                       {
                           Code = mappedMessage.RsCode,
                           Desc = mappedMessage.FaMessage,
                           ParamName = paramName,
                           ParamPath = paramName
                       }
                   };
                return (message, errorList);
            }
            else
                return (mappedMessage, null);
        }
        private async Task ExecuteInvalidTheory(ResponseTest response)
        {
            var strResponse = @"";

            var expectedResponse = response;

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = expectedResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var (message,errorList) = await GenerateError(expectedResponse);
            var expectedResult = ResultTest.Set(message, null, errorList);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
        }
        #endregion

    }
}
