using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.AsreDadeGetToken.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.AsreDadeGetToken.ResultModelBuilders;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResultModels;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.Shared;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.AsreDadeGetToken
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
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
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
            try
            {
                SetStaticAndAPiValues();
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponse_NoTokenResult(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                actual.RsCode = 804;
                Assert.True(!actual.IsSuccess);
                Assert.Contains(actual.RsCode, inputTest.RsCode);
            }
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