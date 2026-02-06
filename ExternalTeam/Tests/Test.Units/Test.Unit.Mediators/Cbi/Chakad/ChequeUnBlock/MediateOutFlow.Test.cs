using System;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Builders.ResppnseModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Mediator.Ex.Chakad.ChequeUnBlock.Shared;
using Mediator.Ex.Chakad.ChequeUnBlock.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Shared;
using Test.Unit.Shared.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Chakad.ChequeUnBlock.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponseModel_BlockerIsNotInTheTransmissionChain(InputTest inputTest)
        {
            var strResponse = @"";
            var expectedResponse = inputTest.RequestBody.JsonDeserialize<FailedResponse>();

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = expectedResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { ChequeUnBlockTestConsts.RequestTraceId, new[] { requestTraceId } } };
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await RequestManager.GetResultMessageByRsCode((int)ChequeUnBlockTestRsCodes.BlockerIsNotInTheTransmissionChain);
            var expectedResult = ResultTest.Set(message, requestTraceId);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedValidationModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponseModel_DatabaseSystemError(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            else
                DispatcherMessage.EndPointResponse = strResponse;

            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { ChequeUnBlockTestConsts.RequestTraceId, new[] { requestTraceId } } };
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expectedResponse = inputTest.RequestBody.JsonDeserialize<FailedValidationResponse>();
            var resultMessage = await RequestManager.GetResultMessageByRsCode((int)ChequeUnBlockTestRsCodes.DatabaseSystemError);
            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expectedResult = ResultTest.Set(resultMessage, requestTraceId);
            var rerrorMessage = await RequestManager.GetResultMessageByRsCode((int)ChequeUnBlockTestRsCodes.WrongInputParameters);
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
                Assert.Equal(ChequeUnBlockTestConsts.ApplicationJson, DispatcherMessage.ContentType);
                Assert.Equal((int)ChequeUnBlockTestRsCodes.UnknownError, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
                Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            }
        }

        [Fact]
        public async Task MediateOutFlow_GenerateSuccessResponseModel_SuccessResult()
        {
            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { ChequeUnBlockTestConsts.RequestTraceId, new[] { requestTraceId } } };

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.NoContent;
            var successMessage = await RequestManager.GetResultMessageByRsCode((int)ChequeUnBlockTestRsCodes.SuccessResult);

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
