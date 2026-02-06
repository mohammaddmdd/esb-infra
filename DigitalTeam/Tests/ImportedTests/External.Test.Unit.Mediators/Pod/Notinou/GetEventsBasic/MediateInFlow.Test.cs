using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.Notinou.GetEventsBasic.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Pod.Notinou.GetEventsBasic.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Pod.Notinou.GetEventsBasic.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Notinou.GetEventsBasic
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Pod.GetEventsBasic.Mediator>
    {
        #region Fields

        private const int CountModelPeroperties = ConstVariables.CountModelPeroperties;

        #endregion

        #region Private Methods

        private void SetStaticValuesAndApiConfigs()
        {
            DispatcherMessage.StaticValues[ConstVariables.KeyDefaultPageSize] = RandomGenerator.LongMaker.Get(0, 1000).ToSafeString();
            DispatcherMessage.ApiOptions[ConstVariables.KeyNotinouToken] = RandomGenerator.StringMaker.Get();
        }

        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetStaticValuesAndApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings.Count, CountModelPeroperties);
            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(ValidTestData.ContentType_Json, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.RequestHeaders[ConstVariables.KeyApiToken][0], DispatcherMessage.ApiOptions[ConstVariables.KeyNotinouToken]);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeyPrimaryId], BaseRequestModelBuilder.ValidModel.PrimaryId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeyPrimaryIdType], BaseRequestModelBuilder.ValidModel.PrimaryIdType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeySecondaryId], BaseRequestModelBuilder.ValidModel.SecondaryId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeySecondaryIdType], BaseRequestModelBuilder.ValidModel.SecondaryIdType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeyOwner], BaseRequestModelBuilder.ValidModel.Owner.GetValueOrDefault().ToString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeyOffset], BaseRequestModelBuilder.ValidModel.Offset.GetValueOrDefault().ToString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeySize], BaseRequestModelBuilder.ValidModel.Size.GetValueOrDefault().ToString());
        }

        [Theory]
        [MemberData(nameof(Size.InvalidModel), MemberType = typeof(Size))]
        public async Task MediateInFlow_GenerateInvalidSize_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetStaticValuesAndApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings[ConstVariables.KeySize], DispatcherMessage.StaticValues[ConstVariables.KeyDefaultPageSize]);
        }

        [Theory]
        [MemberData(nameof(PrimaryId.InvalidModel), MemberType = typeof(PrimaryId))]
        public async Task MediateInFlow_GenerateInvalidPrimaryId_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetStaticValuesAndApiConfigs();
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
                SetStaticValuesAndApiConfigs();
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
