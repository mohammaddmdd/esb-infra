using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli.Builders.ResultModelBuilder;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Mediator.Dgt.Pod.Podium.InsertVosoli.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.InsertVosoli.Mediator>
    {
        #region Fields

        private readonly ResultDataModelBuilder _resultDataModelBuilder;
        private readonly ResponseModelBuilder _responseModelBuilder;

        #endregion

        #region Constructor

        public MediateOutFlow()
        {
            _resultDataModelBuilder = new ResultDataModelBuilder();
            _responseModelBuilder = new ResponseModelBuilder();
        }

        #endregion

        #region Private Methods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues["InsertVosoliDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
            DispatcherMessage.StaticValues["DgtPodPodiumSource"] = RandomGenerator.StringMaker.GetNumeric(3);
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult()
        {
            DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidFailedModel.ToJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<Result>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            var response = @"";

            if (string.IsNullOrEmpty(response))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = response;

            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var expectedResult = _resultDataModelBuilder.CreateSuccessful(BaseResponseModelBuilder.ValidModel);

            actual.Should().BeEquivalentTo(expectedResult);
            Assert.True(actual.IsSuccess);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidInnerResult), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidInnerResultResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<Result>>(DispatcherMessage.EndPointResponse);

            Assert.False(actual.IsSuccess);
            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidInnerResultString), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidInnerResultStringResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<Result>>(DispatcherMessage.EndPointResponse);

            Assert.False(actual.IsSuccess);
            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidInnerResultException), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidInnerResultResponse_ThrowsException(InputTest inputTest)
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

                Assert.False(actual.IsSuccess);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            }
        }
    }
}