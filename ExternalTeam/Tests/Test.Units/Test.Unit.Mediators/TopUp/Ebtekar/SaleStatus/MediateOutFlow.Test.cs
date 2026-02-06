using Xunit;
using System.Threading.Tasks;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Mediator.Ex.Topup.Ebtekar.SaleStatus.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Models;

namespace Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Topup.Ebtekar.SaleStatus.Mediator>
    {        
        [Fact]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult()
        {
            var successTest = BaseResponseModelBuilder.SuccessResponse;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = successTest.ToJson();

            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await RequestManager.GetThirdPartyResultMessagesOrSelectRsCode("TopupEbtekar", "0", 4129, 0);
            
            var expected = ResultTest.Create(message, successTest);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateOutFlow_FailedResponseModel_InvalidData()
        {
            var failedTest = BaseResponseModelBuilder.FailedResponse;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = failedTest.ToJson();

            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await RequestManager.GetThirdPartyResultMessagesOrSelectRsCode("TopupEbtekar", "105", 4129, 0);

            var expected = ResultTest.Create(message, failedTest);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }               
    }
}
