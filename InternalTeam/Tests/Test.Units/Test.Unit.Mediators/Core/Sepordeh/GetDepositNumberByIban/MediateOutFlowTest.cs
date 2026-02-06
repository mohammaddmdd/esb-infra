using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.GetDepositNumberByIban.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.GetDepositNumberByIban.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.GetDepositNumberByIban
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Core.GetDepositNumberByIban.Mediator>
    {
        private readonly ResponseModelBuilder _responseModelBuilder;

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
        }

        [Fact]
        public async Task MediateOutFlow_InvalidData_UnSuccess()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilder.OutFlowInvalidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilder.OutFlowInvalidData.RequestBody;
            }
            else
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
            var inputTest = _responseModelBuilder.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilder.OutFlowValidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();
            var expected = await inputTest.RequestBody.XmlDeserialize<DepositNumberVO>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Equal(expected.DepositNumber, actual.ResultData.DepositNumber);
            Assert.Equal(expected.DepositNumber, DispatcherMessage.GetExtraValue<string>("DepositNumber"));
        }
    }
}
