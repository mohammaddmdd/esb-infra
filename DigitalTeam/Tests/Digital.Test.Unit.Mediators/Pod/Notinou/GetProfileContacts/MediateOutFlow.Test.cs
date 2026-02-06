using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Builders.ResponseModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Shared;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using FluentAssertions;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.GetProfileContacts.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            SetStaticValues();
            DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.SuccessModel.ToSafeJson();
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResultData = ResultTest.Create(successMessage, BaseResponseModelBuilder.SuccessModel);

            actual.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.Message);
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult()
        {
            SetStaticValues();
            var response = ResponseModelBuilder.FailedModel;
            DispatcherMessage.EndPointResponse = response.ToSafeJson();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, RsCodeResource.UnknownError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(actual.Message, response.ErrorDescription);
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponseThirdPartyCode_UnSuccessResult()
        {
            DispatcherMessage.EndPointResponse = ResponseModelBuilder.BuildUnSuccessThirdPartyResponse().ToSafeJson();
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);

            Assert.Equal(actual.RsCode, RsCodeResource.EventsDashboardConnectionError.ToSafeInt());
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.Message);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.ServiceDownResponseValue), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_ServiceDownResponseValue_UnSuccessResult(InputTest inputTest)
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
                Assert.NotNull(actual.Message);
            }
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.NullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulNullResponse_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expected = ResultTest.Create(successMessage, JsonConvert.DeserializeObject<ResponseTest>(inputTest.RequestBody));

            actual.Should().BeEquivalentTo(expected);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues[Settings.DuplicateCode] = "187,102";
        }
    }
}
