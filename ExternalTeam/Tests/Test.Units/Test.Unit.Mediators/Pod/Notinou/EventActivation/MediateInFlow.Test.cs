using Mediator.Dgt.PodNotinou.EventActivation.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Notinou.EventActivation.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Pod.Notinou.EventActivation.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Pod.Notinou.EventActivation.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Notinou.EventActivation
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.EventActivation.Mediator>
    {
        #region Private Methods

        private void SetApiConfigs(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions[ConstVariables.KeyNotinouToken] = RandomGenerator.StringMaker.Get();
        }

        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiConfigs(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var secondaryBodyModel = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

            Assert.Equal(ValidTestData.HttpMethodPatch.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.RequestHeaders[ConstVariables.KeyApiToken][0], DispatcherMessage.ApiOptions[ConstVariables.KeyNotinouToken]);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(secondaryBodyModel.Active, BaseRequestModelBuilder.ValidModel.Active);
            Assert.Equal(secondaryBodyModel.PrimaryId, BaseRequestModelBuilder.ValidModel.PrimaryId);
            Assert.Equal(secondaryBodyModel.PrimaryIdType, BaseRequestModelBuilder.ValidModel.PrimaryIdType);
            Assert.Equal(secondaryBodyModel.SecondaryId, BaseRequestModelBuilder.ValidModel.SecondaryId);
            Assert.Equal(secondaryBodyModel.SecondaryIdType, BaseRequestModelBuilder.ValidModel.SecondaryIdType);
            Assert.Equal(secondaryBodyModel.EventId, BaseRequestModelBuilder.ValidModel.EventId);
        }

        [Theory]
        [MemberData(nameof(Active.InvalidModel), MemberType = typeof(Active))]
        public async Task MediateInFlow_GenerateInvalidActive_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs(DispatcherMessage);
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

        [Theory]
        [MemberData(nameof(PrimaryId.InvalidModel), MemberType = typeof(PrimaryId))]
        public async Task MediateInFlow_GenerateInvalidPrimaryId_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs(DispatcherMessage);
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

        [Theory]
        [MemberData(nameof(PrimaryIdType.InvalidModel), MemberType = typeof(PrimaryIdType))]
        public async Task MediateInFlow_GenerateInvalidPrimaryIdType_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs(DispatcherMessage);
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

        [Theory]
        [MemberData(nameof(EventId.InvalidModel), MemberType = typeof(EventId))]
        public async Task MediateInFlow_GenerateInvalidEventId_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs(DispatcherMessage);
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
    }
}
