using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.GetMyDesigns.Builders.RequestModelBuilder;
using Test.Unit.Mediators.ModernBanking.GetMyDesigns.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.ModernBanking.GetMyDesigns.Models;
using Test.Unit.Mediators.ModernBanking.GetMyDesigns.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetMyDesigns
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.ModernBanking.GetMyDesigns.Mediator>
    {
        public MediateInFlowTest()
        {
            InitializeSettings();
        }

        [Theory]
        [MemberData(nameof(PageNumber.InFlowInvalidData), MemberType = typeof(PageNumber))]
        public async Task MediateInFlow_InvalidPageNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(OptionalCreationTimestampFrom.InFlowInvalidData), MemberType = typeof(OptionalCreationTimestampFrom))]
        public async Task MediateInFlow_InvalidOptionalCreationTimestampFromFormat_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(OptionalCreationTimestampTo.InFlowInvalidData), MemberType = typeof(OptionalCreationTimestampTo))]
        public async Task MediateInFlow_InvalidOptionalCreationTimestampToFormat_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Fact]
        public async Task MediateInflow_NoAccessToken_ThrowException()
        {
            InputTest inputTest = InputTest.Set(new int[]
                { RsCodeResource.UnknownError.ToSafeInt() }, "", new[] { Consts.Header });
            try
            {

                DispatcherMessage.RequestHeaders.Remove(Consts.InputTokenName);
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Equal("Header", errorPath);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            }
        }

        [Theory]
        [MemberData(nameof(OptionalCreationTimestampFrom.InFlowValidData), MemberType = typeof(OptionalCreationTimestampFrom))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalCreationTimestampFrom_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalCreationTimestampTo.InFlowValidData), MemberType = typeof(OptionalCreationTimestampTo))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalCreationTimestampTo_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalId.InFlowValidData), MemberType = typeof(OptionalId))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalId_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalIsEnable.InFlowValidData), MemberType = typeof(OptionalIsEnable))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalIsEnable_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalPageSize.InFlowValidData), MemberType = typeof(OptionalPageSize))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalPageSize_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalTitle.InFlowValidData), MemberType = typeof(OptionalTitle))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalTitle_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }

        #region Private method
        private void InitializeSettings()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.RequestHeaders.Add("AccessToken", new string[] { RandomGenerator.StringMaker.Get() });
        }
        private async Task SuccessModeAssersion(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expectedOutput = JsonConvert.DeserializeObject<InputRequestTestModel>(inputTest.RequestBody);
            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.pageNumber"], expectedOutput.PageNumber.ToSafeString());

            if (expectedOutput.PageSize != null)
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.pageSize"], expectedOutput.PageSize.ToSafeString());
            if (expectedOutput.IsEnable != null)
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.isEnable"], expectedOutput.IsEnable.ToSafeString());
            if (expectedOutput.Id != null)
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.id"], expectedOutput.Id.ToSafeString());
            if (!string.IsNullOrEmpty(expectedOutput.CreationTimestampFrom))
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.creationTimestampFrom"], CommonHelper.ToGregorianDateTimeStringWithFormat(expectedOutput.CreationTimestampFrom, "yyyy/MM/dd HH:mm:ss", "yyyy-MM-ddTHH:mm:sszzz"));
            if (!string.IsNullOrEmpty(expectedOutput.CreationTimestampTo))
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.creationTimestampTo"], CommonHelper.ToGregorianDateTimeStringWithFormat(expectedOutput.CreationTimestampTo, "yyyy/MM/dd HH:mm:ss", "yyyy-MM-ddTHH:mm:sszzz"));
        }
        #endregion
    }
}
