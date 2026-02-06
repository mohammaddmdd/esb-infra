using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.StartInstance.Builders.RequestModelBuilder;
using Test.Unit.Mediators.ModernBanking.StartInstance.Builders.RequestModelBuilder.Properties;
 
using Test.Unit.Mediators.ModernBanking.StartInstance.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.StartInstance
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.ModernBanking.StartInstance.Mediator>
    {
        public MediateInFlowTest()
        {
            InitializeSettings();
        }

        [Theory]
        [MemberData(nameof(DesignId.InFlowInvalidData), MemberType = typeof(DesignId))]
        public async Task MediateInFlow_InvalidDesignId_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(Data.InFlowInvalidData), MemberType = typeof(Data))]
        public async Task MediateInFlow_InvalidData_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(Amount.InFlowInvalidData), MemberType = typeof(Amount))]
        public async Task MediateInFlow_InvalidAmount_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(DestinationDeposit.InFlowInvalidData), MemberType = typeof(DestinationDeposit))]
        public async Task MediateInFlow_InvalidDestinationDeposit_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(OptionalSourceComment.InFlowValidData), MemberType = typeof(OptionalSourceComment))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalSourceComment_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalDestinationComment.InFlowValidData), MemberType = typeof(OptionalDestinationComment))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalDestinationComment_Success(InputTest inputTest)
        {
            await SuccessModeAssersion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalPaymentId.InFlowValidData), MemberType = typeof(OptionalPaymentId))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalPaymentId_Success(InputTest inputTest)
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
            var expectedOutput = JsonConvert.DeserializeObject<Test.Unit.Mediators.ModernBanking.StartInstance.Models.InputRequestTestModel>(inputTest.RequestBody);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(actual.GetJsonStrPropValue("designId"), expectedOutput.DesignId.ToSafeString());
            Assert.Equal(actual.GetJsonStrPropValue("data.amount"), expectedOutput.Data.Amount);
            Assert.Equal(actual.GetJsonStrPropValue("data.destinationDeposit"), expectedOutput.Data.DestinationDeposit);
            if(!string.IsNullOrEmpty(expectedOutput.Data.SourceComment))
            Assert.Equal(actual.GetJsonStrPropValue("data.sourceComment"), expectedOutput.Data.SourceComment);
            if (!string.IsNullOrEmpty(expectedOutput.Data.DestinationComment))
                Assert.Equal(actual.GetJsonStrPropValue("data.destinationComment"), expectedOutput.Data.DestinationComment);
            if (!string.IsNullOrEmpty(expectedOutput.Data.PaymentId))
                Assert.Equal(actual.GetJsonStrPropValue("data.paymentId"), expectedOutput.Data.PaymentId);
            
        }


        #endregion
    }
}
