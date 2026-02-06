using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.SearchGroupSatnaDetails.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_InvalidData_UnSuccess()
        {
            var strResponse = @"";
            var inputTest = ResponseModelBuilder.InvalidData;

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = ResponseModelBuilder.ValidData;

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.True(actual.IsSuccess);
        }
    }
}
