using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Notinou.GetProfileActions.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Pod.Notinou.GetProfileActions.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Pod.Notinou.GetProfileActions.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Notinou.GetProfileActions
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.GetProfileActions.Mediator>
    {
        private const int CountModelPeroperties = ConstVariables.CountModelPeroperties;

        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions[ConstVariables.KeyNotinouToken] = RandomGenerator.StringMaker.Get();
        }

        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings.Count, CountModelPeroperties);
            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.RequestHeaders[ConstVariables.KeyApiToken][0], DispatcherMessage.ApiOptions[ConstVariables.KeyNotinouToken]);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeyPrimaryId], BaseRequestModelBuilder.ValidModel.PrimaryId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeyPrimaryIdType], BaseRequestModelBuilder.ValidModel.PrimaryIdType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeyEventId], BaseRequestModelBuilder.ValidModel.EventId.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeySecondaryId], BaseRequestModelBuilder.ValidModel.SecondaryId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeySecondaryIdType], BaseRequestModelBuilder.ValidModel.SecondaryIdType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeyOwner], BaseRequestModelBuilder.ValidModel.Owner.GetValueOrDefault().ToString());
        }

        [Theory]
        [MemberData(nameof(EventId.InvalidModel), MemberType = typeof(EventId))]
        public async Task MediateInFlow_GenerateInvalidEventId_ThrowsException(InputTest inputTest)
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

        [Theory]
        [MemberData(nameof(PrimaryId.InvalidModel), MemberType = typeof(PrimaryId))]
        public async Task MediateInFlow_GenerateInvalidPrimaryId_ThrowsException(InputTest inputTest)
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

        [Theory]
        [MemberData(nameof(PrimaryIdType.InvalidModel), MemberType = typeof(PrimaryIdType))]
        public async Task MediateInFlow_GenerateInvalidPrimaryIdType_ThrowsException(InputTest inputTest)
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
    }
}
