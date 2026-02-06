using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.ReverseUnsuccessfullyDocuments.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Mediators.Core.Sepordeh.ReverseUnsuccessfullyDocuments.Models;

namespace Test.Unit.Mediators.Core.Sepordeh.ReverseUnsuccessfullyDocuments
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.ReverseUnsuccessfullyDocuments.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilder;
        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilderSuccess();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilder.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilder.OutFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.True(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_Unsuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }
    }
}