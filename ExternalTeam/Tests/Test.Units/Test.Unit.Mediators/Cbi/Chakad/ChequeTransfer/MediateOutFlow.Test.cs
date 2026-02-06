using Xunit;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Chakad.ChequeTransfer.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Shared;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Chakad.ChequeTransfer.Mediator>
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
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { ChakadChequeTransferConsts.RequestTraceId, new[] { requestTraceId } } };

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(ChakadChequeTransferConsts.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single().ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            Assert.Equal(((int)RsCodeType.SuccessResult).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            Assert.Equal("True", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.Equal(requestTraceId, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.RequestTraceId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ResultCode"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.ResultCode"));
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedValidationModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ChakadFailedResponseModel_HasReturnedCheque(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = inputResponse;
            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { ChakadChequeTransferConsts.RequestTraceId, new[] { requestTraceId } } };
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData"));
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.ResultCode"));
            Assert.Equal(((int)RsCodeType.WrongInputParameters).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList[0].Code"));
            Assert.Equal(requestTraceId, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.RequestTraceId"));
            Assert.Equal(((int)RsCodeType.SubmittedDataNotSetAccordingServiceDocument).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));

            var expectedError = inputTest.RequestBody.GetJsonStrPropValue("ErrorMessage").ToJobject().First.ToString();
            var expectedErrorKey = expectedError.Split(':')[0].JsonDeserialize<string>();
            Assert.Equal(expectedErrorKey.Split('.')[1], DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList[0].ParamName"));
            Assert.Equal(expectedErrorKey, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList[0].ParamPath"));
        }
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ChakadFailedResponseModel_InvalidSubmittedData(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = inputResponse;
            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { ChakadChequeTransferConsts.RequestTraceId, new[] { requestTraceId } } };

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.NotEmpty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData"));
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(requestTraceId, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.RequestTraceId"));
            Assert.Equal(((int)RsCodeType.SubmittedDataNotSetAccordingServiceDocument).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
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
                Assert.Equal(ChakadChequeTransferConsts.JsonContentType, DispatcherMessage.ContentType);
                Assert.Equal((int)RsCodeType.UnknownError, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
                Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            }
        }
    }
}
