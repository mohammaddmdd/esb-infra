using System;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.Deactivation.Models;
using Test.Unit.Mediators.Cbi.Chakad.Deactivation.Builders.ResppnseModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Mediator.Ex.Chakad.Deactivation.Shared;
using Mediator.Ex.Chakad.Deactivation.Models;
using Test.Unit.Mediators.Cbi.Chakad.Deactivation.Shared;
using Test.Unit.Shared.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Chakad.Deactivation
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Chakad.Deactivation.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponseModel_RequestPersonNotAvailable(InputTest inputTest)
        {
            var strResponse = @"";
            var expectedResponse = inputTest.RequestBody.JsonDeserialize<FailedResponse>();

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = expectedResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { DeactivationTestConst.RequestTraceId, new[] { requestTraceId } } };
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await RequestManager.GetResultMessageByRsCode((int)RsCodeTypesTest.RequestPersonNotAvailable);
            var expectedResult = ResultTest.Set(message, requestTraceId);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedValidationModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponseModel_RequestDateTimeNotValid(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { DeactivationTestConst.RequestTraceId, new[] { requestTraceId } } };
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expectedResponse = inputTest.RequestBody.JsonDeserialize<FailedValidationResponse>();
            var resultMessage = await RequestManager.GetResultMessageByRsCode((int)RsCodeTypesTest.RequestDateTimeNotValid);
            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expectedResult = ResultTest.Set(resultMessage, requestTraceId);
            var rerrorMessage = await RequestManager.GetResultMessageByRsCode((int)RsCodeTypesTest.WrongInputParameters);
            expectedResult.ErrorList = CreateErrorList(expectedResponse, rerrorMessage);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateOutFlow_InvalidData_UnSuccess()
        {
            try
            {
                var response = @"";
                if (string.IsNullOrWhiteSpace(response))
                {
                    response = RandomGenerator.StringMaker.Get();
                }
                DispatcherMessage.EndPointResponse = response;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                Assert.NotEmpty(DispatcherMessage.EndPointResponse);
                Assert.Equal(DeactivationTestConst.ApplicationJson, DispatcherMessage.ContentType);
                Assert.Equal((int)RsCodeTypesTest.UnknownError, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
                Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            }
        }

        [Fact]
        public async Task MediateOutFlow_GenerateSuccessResponseModel_SuccessResult()
        {
            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { DeactivationTestConst.RequestTraceId, new[] { requestTraceId } } };

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.NoContent;
            var successMessage = await RequestManager.GetResultMessageByRsCode((int)DeActivationRsCodes.SuccessResult);

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expectedResult = ResultTest.Set(successMessage, requestTraceId);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
        }

        #region PrivateMethods
        private List<ErrorItem> CreateErrorList(FailedValidationResponse failedResponse, Message errorMessage)
        {
            if (failedResponse == null || !failedResponse.ErrorMessage.Any())
                return null;
            var errorList = failedResponse.ErrorMessage?.Where(e => !e.Key.Trim().Contains(' '))?
                .Select(e =>
                new ErrorItem
                {
                    Desc = errorMessage.FaMessage,
                    Code = errorMessage.RsCode,
                    ParamName = e.Key.Split('.').LastOrDefault(),
                    ParamPath = e.Key
                })?.ToList();
            return errorList;
        }
        #endregion

    }
}
