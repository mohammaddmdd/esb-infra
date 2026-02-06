using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.Transit.Builders.RequestModelBuilder;
using Test.Unit.Mediators.ModernBanking.Transit.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.ModernBanking.Transit.Builders.RequestModelBuilder.Properties.Data;
using Test.Unit.Mediators.ModernBanking.Transit.Models;
using Test.Unit.Mediators.ModernBanking.Transit.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.Transit
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.ModernBanking.Transit.Mediator>
    {
        public MediateInFlowTest()
        {
            InitializeSettings();
        }

        [Theory]
        [MemberData(nameof(InstanceId.InFlowInvalidData), MemberType = typeof(InstanceId))]
        public async Task MediateInFlow_InvalidInstanceId_ThrowsException(InputTest inputTest)
        {
            try
            {
                await CommonFailedAssersion(inputTest);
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
        [MemberData(nameof(IsSigned.InFlowInvalidData), MemberType = typeof(IsSigned))]
        public async Task MediateInFlow_InvalidIsSigned_ThrowsException(InputTest inputTest)
        {
            try
            {
                await CommonFailedAssersion(inputTest);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath) && actual.ErrorList != null) 
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    Assert.NotEmpty(actual.ErrorList?.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }


        [Theory]
        [MemberData(nameof(RowVersion.InFlowInvalidData), MemberType = typeof(RowVersion))]
        public async Task MediateInFlow_InvalidRowVersion_ThrowsException(InputTest inputTest)
        {
            try
            {
                await CommonFailedAssersion(inputTest);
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
        [MemberData(nameof(TransitionName.InFlowInvalidData), MemberType = typeof(TransitionName))]
        public async Task MediateInFlow_InvalidTransitionName_ThrowsException(InputTest inputTest)
        {
            try
            {
                await CommonFailedAssersion(inputTest);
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
        private async Task CommonFailedAssersion(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(false);
        }
        private async Task SuccessModeAssersion(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expectedOutput = JsonConvert.DeserializeObject<InputRequestTestModel>(inputTest.RequestBody);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(actual.GetJsonStrPropValue("instanceId"), expectedOutput.InstanceId.ToSafeString());
            Assert.Equal(actual.GetJsonStrPropValue("rowVersion"), expectedOutput.RowVersion.ToSafeString());
            Assert.Equal(actual.GetJsonStrPropValue("transitionName"), expectedOutput.TransitionName.ToSafeString());
            Assert.Equal(actual.GetJsonStrPropValue("data").GetJsonStrPropValue("IsSigned"), expectedOutput.Data.IsSigned.ToString());
        }
        #endregion
    }
}