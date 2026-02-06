using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Switch.AtmReportChanges.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Switch.AtmReportChanges.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Switch.AtmReportChanges.Models;
using Test.Unit.Mediators.Switch.AtmReportChanges.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Switch.AtmReportChanges
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Switch.AtmReportChanges.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(FromDate.InFlowInvalidData), MemberType = typeof(FromDate))]
        public async Task MediateInFlow_GenerateInvalidFromDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                SetExtraValues();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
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
        [MemberData(nameof(ToDate.InFlowInvalidData), MemberType = typeof(ToDate))]
        public async Task MediateInFlow_GenerateInvalidToDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                SetExtraValues();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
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
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            SetExtraValues();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expectedOutput = OutputRequestTestModel.Create(JsonConvert.DeserializeObject<InputRequestTestModel>(inputTest.RequestBody));
          
            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["from"], expectedOutput["from"]);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["to"], expectedOutput["to"]);
        }

        #region PrivateMethods
        private void SetExtraValues()
        {
            var switchToken = RandomGenerator.StringMaker.Get();
            var xSRFTOKEN = RandomGenerator.StringMaker.Get();
            var refreshToken = RandomGenerator.StringMaker.Get();
            DispatcherMessage.SetExtraValue("SwitchToken", switchToken);
            DispatcherMessage.SetExtraValue("XSRF-TOKEN", xSRFTOKEN);
            DispatcherMessage.SetExtraValue("RefreshToken", refreshToken);


        }
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions.Add(Consts.SwitchOrigin, RandomGenerator.StringMaker.Get());
        }
        #endregion
    }
}