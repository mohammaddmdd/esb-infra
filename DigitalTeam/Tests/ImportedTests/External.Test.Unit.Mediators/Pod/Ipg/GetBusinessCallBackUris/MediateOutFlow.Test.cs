using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Mediators.Pod.Ipg.GetRedirectUri.Builders.ResponseModelBuilder;
using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models;
using Test.Unit.Shared.Generators;
//using Test.Unit.Mediators.Pod.Ipg.GetBusinessCallBackUris.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Pod.Ipg.GetBusinessCallBackUris.Builders.ResultModelBuilders;
using FluentAssertions;

namespace Test.Unit.Mediators.Pod.Ipg.GetRedirectUri
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.PodIpg.GetBusinessCallBackUris.Mediator>
    {
        private readonly ResultModelBuilder _resultModelBuilder;
        public MediateOutFlow()
        {
            _resultModelBuilder = new ResultModelBuilder();
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult()
        {
            var strResponse = @"";
            var createdReponse = BaseResponseModelBuilder.ValidFailedModel;
            if (string.IsNullOrEmpty(strResponse))
            {
                DispatcherMessage.EndPointResponse = createdReponse.ToJson();
            }

            else
                DispatcherMessage.EndPointResponse = strResponse;

            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.StaticValues["DuplicateCodes"] = RandomGenerator.StringMaker.Get();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.CreateUnSuccessfulResult(createdReponse);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_OnMaxSize(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.StaticValues["DuplicateCodes"] = $"{RandomGenerator.IntegerMaker.Get(0, 10).ToString()},{RandomGenerator.IntegerMaker.Get(10, 20).ToString()}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.CallBackUris);

        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var strResponse = @"";
            var createdReponse = BaseResponseModelBuilder.ValidSuccessModel;
            if (string.IsNullOrEmpty(strResponse))
            {
                DispatcherMessage.EndPointResponse = createdReponse.ToJson();
            }

            else
                DispatcherMessage.EndPointResponse = strResponse;

            DispatcherMessage.StaticValues["DuplicateCodes"] = $"{RandomGenerator.IntegerMaker.Get(0, 10).ToString()},{RandomGenerator.IntegerMaker.Get(10, 20).ToString()}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.CreateSuccessfulResult(createdReponse);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(actual.RsCode, RsCodeResource.SuccessResult.ToSafeInt());
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotNull(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.CallBackUris);
        }
    }
}