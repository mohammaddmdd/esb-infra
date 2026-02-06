using Xunit;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Shared;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Models;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Wallet.AccountBalance
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Wallet.AccountBalance.Mediator>
    {
        private readonly BaseResponseModelBuilder _responseModelBuilder;
        public MediateOutFlowTest()
        {
            _responseModelBuilder = new BaseResponseModelBuilder();
        }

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
            var res = _responseModelBuilder.SuccessResponseModel;
            var expectedResult = ResultTest.Create(successMessage, res.Message);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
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
            Assert.Equal(actual.Message, _responseModelBuilder.UnknownErrorCodeModel.Message.Result.ErrorDesc);
        }

        [Fact]
        public async Task MediateOutFlow_UnsuccessResponse_UnsuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.UnsuccessResponseModel.ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var unsuccessMessage = await RequestManager.GetThirdPartyResultMessages("Wallet", _responseModelBuilder.UnsuccessResponseModel.Message.Result.ErrorCode.ToString());
            var expectedResult = ResultTest.Create(unsuccessMessage, _responseModelBuilder.UnsuccessResponseModel.Message);

            var compareResult = ObjectComparer.Compare(actual, expectedResult);
            Assert.Empty(compareResult);

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        //[Fact]
        //public async Task MediateOutFlow_UnsuccessWithDuplicateCodesResponse_UnsuccessResult()
        //{
        //    var responseDuplicateCode = _responseModelBuilder.UnsuccessDuplicateCodeResponseModel;
        //    DispatcherMessage.EndPointResponse = responseDuplicateCode.ToJson();
        //    await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

        //    var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
        //    var unSuccessThirdPartyMessage = await RequestManager.GetThirdPartyResultMessages("SSODup", responseDuplicateCode.RsCode.ToString());
        //    var expectedResult = ResultTest.Create(unSuccessThirdPartyMessage, responseDuplicateCode);

        //    Assert.Equal(actual.RsCode, expectedResult.RsCode);
        //    Assert.False(actual.IsSuccess);
        //    Assert.Null(actual.ErrorList);
        //    Assert.Equal(actual.Message, responseDuplicateCode.ErrorMessage.Message);
        //}

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessNullPerPropertyModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullPerPropertyResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var res = inputTest.RequestBody.JsonDeserialize<ResponseTest>();
            var expectedResult = ResultTest.Create(successMessage, res.Message);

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


        [Fact]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult()
        {
            var successTest = BaseResponseModelBuilder.SuccessTestModel;
            var strResponse = $@"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = successTest.ToJson();

            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(WalletConst.JsonContentType, DispatcherMessage.ContentType);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var message = await RequestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
            var expected = ResultTest.Create(message, successTest.Message);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateOutFlow_InvaildResponse_ThrowException()
        {
            try
            {
                var strResponse = $@"";
                DispatcherMessage.EndPointResponse = strResponse;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                Assert.Equal(RsCodeResource.UnknownError, actual.RsCode.ToString());
                Assert.False(actual.IsSuccess);
                Assert.Equal(WalletConst.JsonContentType, DispatcherMessage.ContentType);
            }
        }

        [Fact]
        public async Task MediateOutFlow_FailedResponseModel_InvalidData()
        {
            var failedTest = BaseResponseModelBuilder.UnsuccessTestInvalidModel;
            var strResponse = $@"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = failedTest.ToJson();

            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(WalletConst.JsonContentType, DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultTest>();
            var message = await RequestManager.GetResultMessageByRsCode(RandomGenerator.IntegerMaker.Get(100, 500));
            var expected = ResultTest.Create(message, failedTest.Message);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }
    }
}