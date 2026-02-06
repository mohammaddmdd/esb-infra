using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cms.CreditCard.CloseCardAccount.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cms.CreditCard.CloseCardAccount.Models;
using Xunit;

namespace Test.Unit.Mediators.Cms.CreditCard.CloseCardAccount
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Cms.CloseCardAccount.Mediator>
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
            var inputTest = _responseModelBuilder.InvalidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilder.InvalidData.RequestBody;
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
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();
            var expected = inputTest.RequestBody.JsonDeserialize<ResponseModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Equal(expected.CardAccountStateType, actual.ResultData.CardAccountStateType);
            Assert.Equal(expected.CardAccountStateTitle, actual.ResultData.CardAccountStateTitle);
            Assert.Equal(expected.CardAccountNextState, actual.ResultData.CardAccountNextState);
            Assert.Equal(expected.CardAccountNextStateTitle, actual.ResultData.CardAccountNextStateTitle);
        }
    }
}
