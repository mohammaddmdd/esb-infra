using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Mediators.ModernBanking.GetLoanInstallments.Builders.RequestModelBuilder;
using System;
using Newtonsoft.Json;
using Test.Unit.Shared.Resources;
using System.Linq;

namespace Test.Unit.Mediators.ModernBanking.GetLoanInstallments
{
    public class MediateInflowTests : MediatorInitializer<Mediator.In.ModernBanking.GetLoanInstallments.Mediator>
    {
        public MediateInflowTests()
        {
            InitiateReq();
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInflow_ValidData_SendToProvider(InputTest inputTest)
        {

            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.EndPointModel.QueryStrings);
            var actual = DispatcherMessage.EndPointModel.QueryStrings;
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("PageNumber")))
            {
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PageNumber"), actual["input.pageNumber"]);
            }
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("RespiteSerial")))
            {
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RespiteSerial"), actual["input.respiteSerial"]);
            }


        }

        [Fact]
        public async Task MediateInflow_NoAccessToken_ThrowException()
        {
            InputTest inputTest = InputTest.Set(new int[]
            { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
            BaseRequestModelBuilder.ValidModel.ToJson(), new[] { "Header" });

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
        [MemberData(nameof(BaseRequestModelBuilder.FaliledModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediatorInflow_InvalidData_ThrowException(InputTest inputTest)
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
        private void InitiateReq()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.RequestHeaders.Add("AccessToken", new string[] { RandomGenerator.StringMaker.Get() });
            DispatcherMessage.RequestHeaders.Add("RequestId", new string[] { RandomGenerator.StringMaker.Get() });

        }
    }
}
