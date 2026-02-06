using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.NajaInsertVirtualVosoli.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.NajaInsertVirtualVosoli.Builders.ResultModelBuilder;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.NajaInsertVirtualVosoli
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Mediator>
    {
        ResultDataModelBuilder resultDataModelBuilder;
        public MediateOutFlow()
        {
            resultDataModelBuilder = new ResultDataModelBuilder();
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidResponseModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var expectedResultData = resultDataModelBuilder.CreateSuccessfull(BaseResponseModelBuilder.ValidResponseModel);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData.ResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessRecordIsRepeatedResponse_SuccessResult()
        {
            var response = ResponseModelBuilder.BuildValidRepeatedResponseModel();
            DispatcherMessage.EndPointResponse = response.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var expectedResultData = resultDataModelBuilder.CreateSuccessfull(response);

            actual.ResultData.Should().BeEquivalentTo(expectedResultData.ResultData);
            Assert.Equal(RsCodeResource.DuplicateRecord.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnSuccessResponse), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, inputTest.RsCode.First());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.ReferenceId);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessNullResponse), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessNullResponse_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, inputTest.RsCode.First());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidThirdPartyResult), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidResponseThirdPartyCode_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, inputTest.RsCode.First());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidResponseValue), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidResponseValue_UnSuccessResult(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.EndPointResponse = inputTest.RequestBody;
                SetStaticValues();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Contains(actual.RsCode, inputTest.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues["PodiumDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
            DispatcherMessage.StaticValues["NajaDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
        }

    }
}
