using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Builders.RequestModelBuilder.ExceptionProperties;
using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.OutputRequstModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.UpdateProfileConditions.Mediator>
    {
        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions[Settings.ApiToken] = RandomGenerator.StringMaker.Get();
        }

        #endregion

        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            SetApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            DispatcherMessage.EndPointModel.EndPointUri = "/srv/notinou/v2/profile/biz/events/{id}/conditions";
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(ValidTestData.HttpMethodPut.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.RequestHeaders[ConstVariables.KeyApiToken].Single(), DispatcherMessage.ApiOptions[Settings.ApiToken]);
            Assert.Equal(DispatcherMessage.EndPointModel.EndPointUri, $"/srv/notinou/v2/profile/biz/events/{BaseRequestModelBuilder.SuccessRequestModel.EventId}/conditions");
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel));

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<List<OutputConditionTest>>();
            var expected = BaseRequestModelBuilder.SuccessRequestModel.Conditions?.Select(x => OutputConditionTest.Create(x, Logger)).ToList();
            for (int i = 0; i < actual.Count; i++)
            {
                var compareResult = ObjectComparer.Compare(actual[i], expected[i]);
                Assert.Empty(compareResult);
            }
        }

        [Theory]
        [MemberData(nameof(Conditions.InvalidModel), MemberType = typeof(Conditions))]
        public async Task MediateInFlow_InvalidConditions_Failed(InputTest inputTest)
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
        [MemberData(nameof(PrimaryId.InvalidModel), MemberType = typeof(PrimaryId))]
        public async Task MediateInFlow_InvalidPrimaryId_Failed(InputTest inputTest)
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
        [MemberData(nameof(PrimaryIdType.InvalidModel), MemberType = typeof(PrimaryIdType))]
        public async Task MediateInFlow_InvalidPrimaryIdType_Failed(InputTest inputTest)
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
        [MemberData(nameof(ConditionId.InvalidModel), MemberType = typeof(ConditionId))]
        public async Task MediateInFlow_InvalidConditionId_Failed(InputTest inputTest)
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
        [MemberData(nameof(EventId.InvalidModel), MemberType = typeof(EventId))]
        public async Task MediateInFlow_InvalidEventId_Failed(InputTest inputTest)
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
        [MemberData(nameof(From.InvalidModel), MemberType = typeof(From))]
        public async Task MediateInFlow_InvalidFrom_Failed(InputTest inputTest)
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
        [MemberData(nameof(To.InvalidModel), MemberType = typeof(To))]
        public async Task MediateInFlow_InvalidTo_Failed(InputTest inputTest)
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
        [MemberData(nameof(SendTime.InvalidModel), MemberType = typeof(SendTime))]
        public async Task MediateInFlow_InvalidSendTime_Failed(InputTest inputTest)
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
        [MemberData(nameof(BaseRequestModelBuilder.PropertyExceptionValue), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateOutFlow_InvalidPropertyExceptionValue_Failed(InputTest inputTest)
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
    }
}