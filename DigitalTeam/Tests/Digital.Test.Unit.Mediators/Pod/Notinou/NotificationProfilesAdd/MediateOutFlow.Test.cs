using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Builders.ResponseModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult()
        {
            SetStaticValues();
            DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidModel.ToSafeJson();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.Message);
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult()
        {
            SetStaticValues();
            var response = ResponseModelBuilder.BuildUnSuccessResponse();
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

            Assert.Equal(actual.RsCode, RsCodeResource.InvalidEncryptedBody.ToSafeInt());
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
        [MemberData(nameof(ResponseModelBuilder.SuccessNullModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulNullResponse_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<ResultTest>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.Message);
        }

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues["NotificationProfilesAddDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
            DispatcherMessage.ApiOptions["NotinouToken"] = RandomGenerator.StringMaker.Get();
        }
    }
}
