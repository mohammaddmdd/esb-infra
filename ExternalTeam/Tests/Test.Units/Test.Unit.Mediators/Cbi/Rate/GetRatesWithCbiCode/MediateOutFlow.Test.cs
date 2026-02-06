using System.Collections.Generic;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Shared;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Builders.ResponseModelBuilder;
using Mediator.Ex.Rate.GetRatesWithCbiCode.Models;
using Xunit;
using Test.Unit.Shared.Helpers;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Rate.GetRatesWithCbiCode.Mediator>
    {
        private ResponseModelBuilder responseModelBuilder;

        public MediateOutFlow()
        {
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
                var expectedMessage = await RequestManager.GetResultMessageByRsCode((int)GetRatesWithCbiCodeTestRsCodeType.InvalidServerResponse);
                Assert.Equal(GetRatesWithCbiCodeTestConst.ApplicationJson, DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                Assert.Equal(actual.RsCode, expectedMessage.RsCode);
                Assert.Equal(actual.Message, expectedMessage.FaMessage);
            }
        }

        [Fact]
        public async Task MediateOutFlow_ResponseRatesIsNullSuccessResponseModel_FailedResult()
        {
            try
            {
                var strResponse = @"";

                var expectedResponse = responseModelBuilder.NullRatesSuccessResponse;

                if (string.IsNullOrEmpty(strResponse))
                    DispatcherMessage.EndPointResponse = expectedResponse.ToJson();
                else
                    DispatcherMessage.EndPointResponse = strResponse;

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                var expectedMessage = await RequestManager.GetResultMessageByRsCode((int)GetRatesWithCbiCodeTestRsCodeType.InvalidServerResponse);
                Assert.Equal(GetRatesWithCbiCodeTestConst.ApplicationJson, DispatcherMessage.ContentType);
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
        public void MediateOutFlow_InvalidCurrencyCodeFailedResponseModel_FailedResult() => ExecuteInvalidTheory(responseModelBuilder.InvalidCurrencyCodeFailedResponse);

        [Fact]
        public void MediateOutFlow_RateIsntExistFailedResponseModel_FailedResult() => ExecuteInvalidTheory(responseModelBuilder.RateIsntExistFailedResponse);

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
            var message = await RequestManager.GetResultMessageByRsCode((int)GetRatesWithCbiCodeTestRsCodeType.SuccessResult);
            var rates = expectedResponse.Rates.Select(rate => ResultDataNewCurrencyRateDTOTest.Set(rate)).ToList();
            var expectedResultData = GetRatesWithCbiCodeResultDataTest.Set(rates);
            var expectedResult = ResultTest.Set(message, expectedResultData, null);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
        }

        #endregion

        #region PrivateMethods
        private async Task<List<ErrorItem>> CreateErrorList(ResponseTest response)
        {
            var message = await RequestManager.GetThirdPartyResultMessages(GetRatesWithCbiCodeTestConst.RateResourceName, response.Error);
            var errorList = new List<ErrorItem>();
            errorList.Add(new ErrorItem
            {
                Code = message.RsCode,
                Desc = message.FaMessage
            });

            return errorList;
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
            var message = await RequestManager.GetResultMessageByRsCode((int)GetRatesWithCbiCodeTestRsCodeType.UnknownError);
            var errorList = await CreateErrorList(expectedResponse);
            var expectedResult = ResultTest.Set(message, null, errorList);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
        }
        #endregion

    }
}
