using Xunit;
using System;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Safteh.EndorsementFinalize.Models;
using Test.Unit.Mediators.Cbi.Simata.EndorsementFinalize.Models;
using Test.Unit.Mediators.Cbi.Simata.EndorsementFinalize.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementFinalize
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Safteh.EndorsementFinalize.Mediator>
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
            var expected = ResultTest.Set(successMessage, successTest);
            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }

        [Fact]
        public async Task MediateOutFlow_InvaildResponse_InvalidServerResponse()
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
                Assert.Equal(RsCodeResource.InvalidServerResponse, actual.RsCode.ToString());
                Assert.False(actual.IsSuccess);
                Assert.Equal("application/json", DispatcherMessage.ContentType);
            }
        }

        [Fact]
        public async Task MediateOutFlow_Invalid_UnsuccessResult()
        {
            var unsuccessTest = BaseResponseModelBuilder.UnsuccessTestInvalidModel;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = unsuccessTest.ToJson();
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var errorMessage = await RequestManager.GetThirdPartyResultMessages("Simata", unsuccessTest.ResCode.ToString());
            var expected = ResultTest.Set(errorMessage, unsuccessTest);
            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }
    }
}
