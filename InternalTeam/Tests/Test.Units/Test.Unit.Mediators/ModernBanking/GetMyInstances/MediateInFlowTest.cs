using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.GetMyInstances.Models;
using Test.Unit.Mediators.ModernBanking.GetMyInstances.Builders.RequestModelBuilder;
using Test.Unit.Mediators.ModernBanking.GetMyInstances.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Nest;

namespace Test.Unit.Mediators.ModernBanking.GetMyInstances
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.ModernBanking.GetMyInstances.Mediator>
    {
        public MediateInFlowTest()
        {
            InitializeSettings();
        }

        [Theory]
        [MemberData(nameof(OptionalId.InFlowValidData), MemberType = typeof(OptionalId))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalId_Success(InputTest inputTest)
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
        [MemberData(nameof(OptionalStartedFrom.InFlowInvalidData), MemberType = typeof(OptionalStartedFrom))]
        public async Task MediateInFlow_InvalidOptionalStartedFromFormat_ThrowsException(InputTest inputTest)
        {
            try
            {
                await FailedAssersion(inputTest);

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
        [MemberData(nameof(OptionalStartedFrom.InFlowValidData), MemberType = typeof(OptionalStartedFrom))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullStartedFrom_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalStartedTo.InFlowValidData), MemberType = typeof(OptionalStartedTo))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullStartedTo_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalStartedTo.InFlowInvalidData), MemberType = typeof(OptionalStartedTo))]
        public async Task MediateInFlow_InvalidOptionalStartedTo_ThrowsException(InputTest inputTest)
        {
            try
            {
                await FailedAssersion(inputTest);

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
        [MemberData(nameof(PageNumber.InFlowInvalidData), MemberType = typeof(PageNumber))]
        public async Task MediateInFlow_InvalidPageNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                await FailedAssersion(inputTest);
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
                { RsCodeResource.UnknownError.ToSafeInt() }, "", new[] { "Header" });
            try
            {

                DispatcherMessage.RequestHeaders.Remove("AccessToken");
                await FailedAssersion(inputTest);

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
        [MemberData(nameof(OptionalType.InFlowValidData), MemberType = typeof(OptionalType))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullType_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalStatus.InFlowValidData), MemberType = typeof(OptionalStatus))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullStatus_Success(InputTest inputTest)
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


            if (expectedOutput.PageSize != null)
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.pageSize"], expectedOutput.PageSize.ToSafeString());
            if (expectedOutput.Type != null)
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.type"], expectedOutput.Type.ToSafeString());
            if (expectedOutput.Id != null)
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.id"], expectedOutput.Id.ToSafeString());
            if (!string.IsNullOrEmpty(expectedOutput.StartedTo))
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.startedTo"], CommonHelper.ToGregorianDateTimeStringWithFormat(expectedOutput.StartedTo, "yyyy/MM/dd HH:mm:ss", "yyyy-MM-ddTHH:mm:sszzz"));
            if (!string.IsNullOrEmpty(expectedOutput.StartedFrom))
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.startedFrom"], CommonHelper.ToGregorianDateTimeStringWithFormat(expectedOutput.StartedFrom, "yyyy/MM/dd HH:mm:ss", "yyyy-MM-ddTHH:mm:sszzz"));
            if (expectedOutput.Status != null && expectedOutput.Status.Any())
            {
                string status = "";
                foreach (var item in expectedOutput.Status)
                {
                    status += $@"""input.status"":""{item}&";
                }
                status = expectedOutput.PageNumber.ToSafeString() + $@"&{status}";
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.pageNumber"], status);
            }
            else
            {
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["input.pageNumber"], expectedOutput.PageNumber.ToSafeString());
            }
        }
        private async Task FailedAssersion(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(false);
        }
        #endregion
    }
}
