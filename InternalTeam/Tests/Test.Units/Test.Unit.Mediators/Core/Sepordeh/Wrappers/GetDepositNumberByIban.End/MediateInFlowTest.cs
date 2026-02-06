using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.Wrappers.GetDepositNumberByIban.End.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.Wrappers.GetDepositNumberByIban.End.Models;
using Test.Unit.Shared.Generators;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.Wrappers.GetDepositNumberByIban.End
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.GetDepositNumberByIban.End.Mediator>
    {
        private readonly ResponseModelBuilder _responseModelBuilder;

        public MediateInFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
        }

        [Fact]
        public async Task MediateOutFlow_DepositNumberInExtraValue_Success()
        {
            var depositNumber = RandomGenerator.StringMaker.Get();
            DispatcherMessage.SetExtraValue("DepositNumber", depositNumber);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();

            Assert.True(actual.IsSuccess);
            Assert.Equal(1, actual.RsCode);
            Assert.Equal(depositNumber, actual.ResultData.DepositNumber);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }

        [Fact]
        public async Task MediateOutFlow_ValidDataFromPod_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilder.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilder.InFlowValidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.SetExtraValue("Response-Mediator.Ex.Pod.InquiryPodAccount".ToUpper(), inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.JsonDeserialize<ResponseModelTest>();
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();

            Assert.True(actual.IsSuccess);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.Equal(expected.Message, actual.Message);
            Assert.Equal(expected.ResultData.PodAccount.DepositNumber, actual.ResultData.DepositNumber);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }

        [Fact]
        public async Task MediateOutFlow_InvalidData_UnSuccess()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilder.InFlowInvalidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilder.InFlowInvalidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.SetExtraValue("Response-Mediator.Ex.Pod.InquiryPodAccount".ToUpper(), inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.JsonDeserialize<ResponseModelTest>();
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();

            Assert.False(actual.IsSuccess);
            Assert.Equal(expected.RsCode, actual.RsCode);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }
    }
}
