using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Shared;
using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models;
using Test.Unit.Shared.Helpers;
using Mediator.Ex.Chakad.ChallengeCode.Models;
using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChallengeCode
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Chakad.ChallengeCode.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ChakadSuccessResponseModel_SuccessResult(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            DispatcherMessage.EndPointResponse = inputResponse;
            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { ChallengeCodeConst.RequestTraceId, new[] { requestTraceId } } };
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(ChallengeCodeConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single().ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            Assert.Equal(((int)RsCodeType.SuccessResult).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            Assert.Equal("True", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.Equal(requestTraceId, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.RequestTraceId"));
            
            var actual = DispatcherMessage.EndPointResponse;
            var successMessage = await RequestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
            var expected = ResultTest.CreateSuccess(successMessage, BaseResponseModelBuilder.SuccessResponse, requestTraceId);            

            Assert.Equal(expected.ToJson().GetJsonStrPropValue("ResultData.RequestTraceId"), actual.GetJsonStrPropValue("ResultData.RequestTraceId"));
            Assert.Equal(expected.ToJson().GetJsonStrPropValue("ResultData.ChallengeCode"), actual.GetJsonStrPropValue("ResultData.ChallengeCode"));
            Assert.Equal(expected.ToJson().GetJsonStrPropValue("ResultData.ActivationTicketId"), actual.GetJsonStrPropValue("ResultData.ActivationTicketId"));
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.ValidationFailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ChakadFailedResponseModel_ValidationFailed(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = inputResponse;
            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { ChallengeCodeConst.RequestTraceId, new[] { requestTraceId } } };
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData"));
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(((int)RsCodeType.WrongInputParameters).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList[1].Code"));
            Assert.Equal(requestTraceId, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.RequestTraceId"));
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ChakadFailedResponseModel_InvalidData(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = inputResponse;
            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { ChallengeCodeConst.RequestTraceId, new[] { requestTraceId } } };
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData"));
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(requestTraceId, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.RequestTraceId"));
        }

        [Fact]
        public async Task MediateOutFlow_FualtData_UnSuccess()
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
                Assert.Equal(ChallengeCodeConst.JsonContentType, DispatcherMessage.ContentType);
                Assert.Equal((int)RsCodeType.UnknownError, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
                Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            }
        }
    }
}
