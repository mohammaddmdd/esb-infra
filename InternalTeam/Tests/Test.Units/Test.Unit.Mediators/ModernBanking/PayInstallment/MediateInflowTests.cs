using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.ModernBanking.PayInstallment.Builders.RequestModelBuilder;
using Newtonsoft.Json;
using System.Linq;

namespace Test.Unit.Mediators.ModernBanking.PayInstallment
{
    public class MediateInflowTests: MediatorInitializer<Mediator.In.ModernBanking.PayInstallment.Mediator>
    {
        public MediateInflowTests()
        {
            InitializeSettings();   
        }

        [Fact]
        public async Task MediateInflow_NoAccessToken_ThrowException()
        {
            InputTest inputTest = InputTest.Set(new int[]
            { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
            BaseRequestBuilder.ValidModel.ToJson(), new[] { "Header" });

            try
            {
                DispatcherMessage.RequestHeaders.Remove("AccessToken");
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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
        [MemberData(nameof(BaseRequestBuilder.SuccessModel), MemberType = typeof(BaseRequestBuilder))]
        public async Task MediateInflow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes.ConvertToString());
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();

            Assert.Contains(inputTest.RequestBody.GetJsonStrPropValue("LoanNumber"), DispatcherMessage.EndPointModel.EndPointUri); 
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("RespiteSerial")))
            {
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RespiteSerial"), actual.GetJsonStrPropValue("respiteSerial"));

            }
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DepositNumber"), actual.GetJsonStrPropValue("depositNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Amount"), actual.GetJsonStrPropValue("amount"));

        }

        [Theory]
        [MemberData(nameof (BaseRequestBuilder.FaliledModel),MemberType =typeof(BaseRequestBuilder))]
        public async Task MediateInflow_InvalidData_ThrowException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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
        private void InitializeSettings()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.RequestHeaders.Add("AccessToken", new string[] { RandomGenerator.StringMaker.Get() });
            DispatcherMessage.RequestHeaders.Add("RequestId", new string[] { RandomGenerator.StringMaker.Get() });
        }
    }
}
