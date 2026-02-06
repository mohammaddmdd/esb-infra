using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.GasBillInquiryNew.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.GasBillInquiryNew.Builders.ResultModelBuilder;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models.ResponseModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GasBillInquiryNew
{
    public class MediateOutFlowNew : MediatorInitializer<Mediator.Dgt.Pod.Podium.GasBillInquiry.Mediator>
    {
        ResultDataModelBuilder resultDataModelBuilder;
        public MediateOutFlowNew()
        {
            resultDataModelBuilder = new ResultDataModelBuilder();
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilderNew.SuccsessModel.ToSafeJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var expectedResultData = resultDataModelBuilder.CreateSuccessfull(ResponseModelBuilderNew.SuccsessModel, ResponseModelBuilderNew.SuccsessModel.Result.Result.JsonDeserialize<ResponseInnerResult>());


            actual.ResultData.Should().BeEquivalentTo(expectedResultData.ResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderNew.ValidRecordNotFoundResultModel), MemberType = typeof(ResponseModelBuilderNew))]
        public async Task MediateOutFlow_SuccessRecordNotFoundResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.Equal(inputTest.RsCode[0], actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Null(actual.ResultData.Result);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderNew.InValidResultModel), MemberType = typeof(ResponseModelBuilderNew))]
        public async Task MediateOutFlow_InvalidResponseInnerResult_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.False(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessNullResponse_SuccessfulResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilderNew.BuildFullNullResponse().ToSafeJson();

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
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
            DispatcherMessage.StaticValues["GasBillInquiryDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
        }
    }
}