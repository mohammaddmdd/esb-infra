using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.ChangeLoanFileBranch.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Tashilat.ChangeLoanFileBranch.Models;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.ChangeLoanFileBranch
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.ChangeLoanFileBranch.Mediator>
    {
        private readonly ResponseModelBuilder _responseModelBuilder;

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilder.ValidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilder.ValidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = await inputTest.RequestBody.XmlDeserialize<ResponseModelTest>();
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Equal(expected.ChangeLoanFileBranchVO.FileNumber, actual.ResultData.FileNumber);

        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidData), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidData_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
            {
                requestBody = inputTest.RequestBody;
            }
            else
            {
                requestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }
    }
}