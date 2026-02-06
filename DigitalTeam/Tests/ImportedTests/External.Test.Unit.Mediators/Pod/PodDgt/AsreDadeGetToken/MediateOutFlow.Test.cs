using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Pod.PodDgt.AsreDadeGetToken.Builders.ResponseModelBuilder;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Test.Unit.Shared.Models;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResultModels;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.Shared;
using Test.Unit.Mediators.Pod.Ipg.AccessTokenByRefreshToken.Builders.ResultModelBuilder;
using FluentAssertions;
using Test.Unit.Mediators.Pod.Ipg.AccessTokenByRefreshToken.Builders.ResultModelBuilder;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.PodDgt.AsreDadeGetToken
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodDgt.AsreDadeGetToken.Mediator>
    {

        private readonly ResultModelBuilder _resultModelBuilder;

        public MediateOutFlow()
        {
            _resultModelBuilder = new ResultModelBuilder();
        }

        private void SetStaticAndAPiValues()
        {
            DispatcherMessage.StaticValues[ConstVariables.PodDiffTimeOnExpiration] = "1800";
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            SetStaticAndAPiValues();
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.True(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Result);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.PodBillInquiryDownModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_Error_PodInquiryServiceIsDown(InputTest inputTest)
        {
            SetStaticAndAPiValues();
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.RepeatMediatorStep);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponse_NoTokenResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            actual.RsCode = 804;
            Assert.True(!actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }


        [Fact]
        public async Task MediateOutFlow_SuccessfulResponseWithCode_SuccessfulResult_WithInputString()
        {

            var strResponse = @"";
            var createdReponse = BaseResponseModelBuilder.ValidModel;
            if (string.IsNullOrEmpty(strResponse))
            {
                DispatcherMessage.EndPointResponse = createdReponse.ToJson();
            }

            else
                DispatcherMessage.EndPointResponse = strResponse;

            DispatcherMessage.StaticValues[ConstVariables.PodDiffTimeOnExpiration] = RandomGenerator.IntegerMaker.Get(800, 900).ToString();
            DispatcherMessage.IsSuccessStatusCode = true;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultModelBuilder.CreateSuccessfulResult(createdReponse);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Result);
            Assert.Equal(actual.RsCode, RsCodeResource.SuccessResult.ToSafeInt());
        }


    }
}
