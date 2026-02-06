using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.GroupPaymentValidateFileChecksum.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.GroupPaymentValidateFileChecksum.Models;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentValidateFileChecksum
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.GroupPaymentValidateFileChecksum.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidData), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateInFlow_InvalidData_Unsuccess(InputTest inputTest)
        {
            var strResponse = @"";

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

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.ValidData), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();
            var expected = await inputTest.RequestBody.XmlDeserialize<ResponseModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Equal(expected.FileName, actual.ResultData.FileName);
            Assert.Equal(expected.IsValidChecksum, actual.ResultData.IsValidChecksum);

        }
    }
}
