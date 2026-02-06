using Mediator.In.Core.CancelDDCO.Shared;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.PayaSatna.DirectDebits.CancelDDCO.Builders.ResponseModelBuilder;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.DirectDebits.CancelDDCO
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.CancelDDCO.Mediator>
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

            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
        }

        [Fact]
        public async Task MediateOutFlow_InvalidData_Unsuccess()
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

            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(Consts.ResultContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
        }
    }
}
