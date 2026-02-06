using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Builders.RequestModelBuilder.ExceptionProperties;
using Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models.InputRequestModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models.OutputRequestModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.BatchProfileEventsActivation.Mediator>
    {
        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions[Settings.ApiToken] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.ProfileEventsMaxSize] = ConstVariables.ProfileEventsMaxValue;
        }

        #endregion

        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            SetApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(ValidTestData.HttpMethodPatch.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.RequestHeaders[ConstVariables.KeyApiToken].Single(), DispatcherMessage.ApiOptions[Settings.ApiToken]);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel));
            Assert.Equal(DispatcherMessage.SecondaryBodyBytes,
                BaseRequestModelBuilder.SuccessRequestModel.ProfileEvents?.Select(OutputProfileEventTest.Create).ToList().ToSafeJson().ConvertToBytes());
        }

        [Theory]
        [MemberData(nameof(ProfileEvents.InvalidModel), MemberType = typeof(ProfileEvents))]
        public async Task MediateInFlow_InvalidPrimaryProfiles_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(Active.InvalidModel), MemberType = typeof(Active))]
        public async Task MediateInFlow_InvalidProfileEventsActive_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(ProfileEvents.MaxSizeModel), MemberType = typeof(ProfileEvents))]
        public async Task MediateInFlow_GenerateMoreThanMaxValueSize_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Fact]
        public async Task MediateInFlow_RequestNullOptionalProperties_IgnoreNull()
        {
            SetApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.InputRequestWithFullNullInputProfileEventModel.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var secondaryString = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            var properties = typeof(InputProfileEventTest).GetProperties().Where(x => x.GetCustomAttribute<JsonPropertyAttribute>() == null ||
            x.GetCustomAttribute<JsonPropertyAttribute>() != null && x.GetCustomAttribute<JsonPropertyAttribute>().Required != Required.Always).ToList();
            foreach (var item in properties)
            {
                Assert.DoesNotContain(item.Name, secondaryString);
            }
        }
    }
}