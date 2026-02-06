using Xunit;
using System;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.TopUpGeneral.Purchase.Models;
using Test.Unit.Mediators.TopUp.Purchase.Builders.RequestModelBuilder;
using Test.Unit.Mediators.TopUp.Purchase.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.TopUp.Purchase.Models;
using System.Text;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.TopUp.Purchase
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.TopUpGeneral.Purchase.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult(InputTest inputTest)
        {
            var successTest = BaseResponseModelBuilder.SuccessTestModel;           
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = successTest.ToJson();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EbtekarResult>();            
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            var expected = EbtekarResultTest.Create(inputRequest, successTest);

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

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateOutFlow_FailedResponseModel_InvalidData(InputTest inputTest)
        {
            var failedTest = BaseResponseModelBuilder.UnsuccessTestInvalidModel;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = failedTest.ToJson();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EbtekarResult>();
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            var expected = EbtekarResultTest.Create(inputRequest, failedTest);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }       
    }
}