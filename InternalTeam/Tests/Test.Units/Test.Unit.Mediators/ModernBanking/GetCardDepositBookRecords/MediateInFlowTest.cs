using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Builders.RequestModelBuilder;
using Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Models;
using Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.ModernBanking.GetCardDepositBookRecords.Mediator>
    {
        public MediateInFlowTest()
        {
            InitializeSettings();
        }

        [Theory]
        [MemberData(nameof(Subsystem.InFlowInvalidData), MemberType = typeof(Subsystem))]
        public async Task MediateInFlow_InvalidSubsystem_ThrowsException(InputTest inputTest)
        {
            try
            {
                await ExceptionModeAssersion(inputTest);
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
        [MemberData(nameof(OptionalRequestId.InFlowValidData), MemberType = typeof(OptionalRequestId))]
        public async Task MediateInFlow_ValidOptionalRequestId_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalType.InFlowValidData), MemberType = typeof(OptionalType))]
        public async Task MediateInFlow_ValidOptionalType_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }


        [Theory]
        [MemberData(nameof(OptionalIsSource.InFlowValidData), MemberType = typeof(OptionalIsSource))]
        public async Task MediateInFlow_ValidOptionalIsSource_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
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
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Equal(errorPath, "Header");
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expectedOutput = JsonConvert.DeserializeObject<InputRequestTestModel>(inputTest.RequestBody);
            
            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["subsystem"], expectedOutput.SubSystem.ToString());
            if (!string.IsNullOrEmpty(expectedOutput.Type)) 
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["type"], expectedOutput.Type);
            if (!string.IsNullOrEmpty(expectedOutput.IsSource.ToString())) 
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["isSource"], expectedOutput.IsSource.ToString());
            if (!string.IsNullOrEmpty(expectedOutput.RequestId)) 
                Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["requestId"], expectedOutput.RequestId);


        }

        #region Private Methods

        private async Task ExceptionModeAssersion(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(false);
        }

        private async Task SuccessModeAssersion(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expectedOutput = JsonConvert.DeserializeObject<InputRequestTestModel>(inputTest.RequestBody); 

            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["subsystem"], expectedOutput.SubSystem.ToString());
        }

        private void InitializeSettings()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.RequestHeaders.Add("AccessToken", new string[] { RandomGenerator.StringMaker.Get() });
        }
        #endregion
    }
}