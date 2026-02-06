using Xunit;
using System;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Sso.Models;
using Test.Unit.Mediators.Sso.Builders.ResponseModelBuilder;
using System.Linq;
using Newtonsoft.Json;

namespace Test.Unit.Mediators.Sso
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Sso.BankSign.Mediator>
    {
        #region PrivateFields

        private readonly BaseResponseModelBuilder _responseModelBuilder;

        #endregion

        #region Constructor

        public MediateOutFlow()
        {
            _responseModelBuilder = new BaseResponseModelBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.SuccessResponseModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = response;

            
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(successMessage, _responseModelBuilder.SuccessResponseModel);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            actual.Should().BeEquivalentTo(expectedResult);
            Assert.Equal(expectedResult.RsCode, actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Equal(ValidTestData.ContentType_Json.ToLower(), DispatcherMessage.ContentType.ToLower());
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponseWithNotExistErrorCode_UnsuccessUnknownErrorResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnknownErrorCodeModel.ToJson();
            
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();

            Assert.Equal(actual.RsCode, RsCodeResource.InvalidServerResponse.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, _responseModelBuilder.UnknownErrorCodeModel.ErrorMessage.Message);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnsuccessResponseModel.ToJson();
            
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var unsuccessMessage = await RequestManager.GetThirdPartyResultMessages("SSO", _responseModelBuilder.UnsuccessResponseModel.RsCode.ToString());
            var expectedResult = ResultTest.Create(unsuccessMessage, _responseModelBuilder.UnsuccessResponseModel);

            var compareResult = ObjectComparer.Compare(actual, expectedResult);
            Assert.Empty(compareResult);

            actual.Should().BeEquivalentTo(expectedResult);
            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessWithDuplicateCodesResponse_UnsuccessResult()
        {
            var responseDuplicateCode = _responseModelBuilder.UnsuccessDuplicateCodeResponseModel;
            DispatcherMessage.EndPointResponse = responseDuplicateCode.ToJson();            
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var unSuccessThirdPartyMessage = await RequestManager.GetThirdPartyResultMessages("SSODup", responseDuplicateCode.RsCode.ToString());
            var expectedResult = ResultTest.Create(unSuccessThirdPartyMessage, responseDuplicateCode);

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, responseDuplicateCode.ErrorMessage.Message);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessNullPerPropertyModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullPerPropertyResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = ResultTest.Create(successMessage, inputTest.RequestBody.JsonDeserialize<ResponseTest>());

            var compareResult = ObjectComparer.Compare(actual, expectedResult);
            Assert.Empty(compareResult);

            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, expectedResult.Message);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.NullPerPropertyModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_NullPerPropertyResponse_NotThrowsException(InputTest inputTest)
        {
            var hasException = false;
            try
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;                
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception)
            {
                hasException = true;
            }

            Assert.False(hasException);
        }
        
        //----------------------------------------------------------------------------------------
        [Fact]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult()
        {
            var successTest = BaseResponseModelBuilder.SuccessTestModel;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = successTest.ToJson();
            
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var message =await RequestManager.GetResultMessageByRsCode(1);
            var expected = ResultTest.Create(message,successTest);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateOutFlow_InvaildResponse_ThrowException()
        {
            try
            {
                var strResponse = @"";
                DispatcherMessage.EndPointResponse = strResponse;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                Assert.Equal(RsCodeResource.UnknownError, actual.RsCode.ToString());
                Assert.False(actual.IsSuccess);
                Assert.Equal("application/json", DispatcherMessage.ContentType);
            }
        }

        [Fact]
        public async Task MediateOutFlow_FailedResponseModel_InvalidData()
        {
            var failedTest = BaseResponseModelBuilder.UnsuccessTestInvalidModel;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = failedTest.ToJson();
            
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var message =await RequestManager.GetResultMessageByRsCode(1774);
            var expected = ResultTest.Create(message,failedTest);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }
    }
}
