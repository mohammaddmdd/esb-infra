using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation.Shared;
using Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.GetTransactionInformation.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(TransactionId.InFlowInvalidData), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_InvalidTransactionIdWhenAsyncTrackerIdIsNull_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(AsyncTrackerId.InFlowInvalidData), MemberType = typeof(AsyncTrackerId))]
        public async Task MediateInFlow_InvalidAsyncTrackerIdWhenTransactionIdIsNull_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(FromDate.InFlowInvalidData), MemberType = typeof(FromDate))]
        public async Task MediateInFlow_GenerateInvalidDataFromDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(ToDate.InFlowInvalidData), MemberType = typeof(ToDate))]
        public async Task MediateInFlow_GenerateInvalidDataToDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            CommonAssertion(inputTest);
        }

        [Fact]
        public async Task MediateInFlow_ValidDataForAsyncTrackerId_Success()
        {
            var inputTest = BaseRequestModelBuilder.SuccessModelWithAsyncTrackerId;
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var asyncTrackerId = DispatcherMessage.GetExtraValue<string>("AsyncTrackerId");
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AsyncTrackerId"), asyncTrackerId);
        }

        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Consts.ConnectionName,RandomGenerator.StringMaker.Get()},
                { Consts.TimeOutCommand,RandomGenerator.StringMaker.GetNumeric(5)},
                { Consts.MaxRetryCount,RandomGenerator.StringMaker.GetNumeric(5)},
                { Consts.DbKind,"Sql"},
                { Consts.UseSingletonConnection,RandomGenerator.BoolMaker.Get().ToString()},
             };
            DispatcherMessage.RequestId = RandomGenerator.StringMaker.Get();
        }

        private void CommonAssertion(InputTest inputTest)
        {
            Assert.NotNull(DispatcherMessage.DbRequest);
            Assert.NotEmpty(DispatcherMessage.DbRequest.RequestId);
            Assert.NotEmpty(DispatcherMessage.DbRequest.CommandText);
            Assert.NotNull(DispatcherMessage.DbRequest.Parameters);
            var actual = DispatcherMessage.DbRequest;

            Assert.Equal(DispatcherMessage.ApiOptions[Consts.ConnectionName].ToLower(), actual.ConnectionName);
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.TimeOutCommand].ToSafeInt(), actual.TimeOut);
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.MaxRetryCount].ToSafeInt(), actual.MaxRetryCount);
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.DbKind].ToLower(), actual.DbKind);
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.UseSingletonConnection], actual.UseSingletonConnection.ToSafeString());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionId"), actual.Parameters.FirstOrDefault().Value);
            Assert.Equal(DispatcherMessage.RequestId, actual.RequestId);
        }
        #endregion
    }
}
