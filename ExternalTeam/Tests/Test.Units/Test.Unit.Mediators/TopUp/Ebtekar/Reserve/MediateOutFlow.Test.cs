using Xunit;
using System;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Topup.Ebtekar.Reserve.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.TopUp.Ebtekar.Reserve
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Topup.Ebtekar.Reserve.Mediator>
    {               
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

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await RequestManager.GetThirdPartyResultMessagesOrSelectRsCode("TopupEbtekar", "0");            

            var expected = ResultTest.Create(message, successTest);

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

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await RequestManager.GetThirdPartyResultMessagesOrSelectRsCode("TopupEbtekar", "3");
            
            var expected = ResultTest.Create(message, failedTest);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }                
    }
}
