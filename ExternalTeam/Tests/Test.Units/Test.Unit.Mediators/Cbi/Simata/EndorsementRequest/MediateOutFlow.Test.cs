using Xunit;
using System;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Safteh.EndorsementRequest.Models;
using Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Models;
using Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementRequest
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Safteh.EndorsementRequest.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_SuccessResponse_ESsbSuccessResult()
        {
            var successTest = BaseResponseModelBuilder.SuccessTestModel;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = successTest.ToJson();

            DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            var expected = ResultTest.Create(successMessage, successTest);
            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }

        [Fact]
        public async Task MediateOutFlow_InvalidPromissoryCode_UnsuccessResult()
        {
            var unsuccessTest = BaseResponseModelBuilder.UnsuccessTestInvalidPromissoryCodeModel;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = unsuccessTest.ToJson();
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var errorMessage = await RequestManager.GetThirdPartyResultMessages("Simata", unsuccessTest.ResCode.ToString());
            var expected = ResultTest.Create(errorMessage, unsuccessTest);
            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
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
    }
}
