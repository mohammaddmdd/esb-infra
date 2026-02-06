using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cms.Wrappers.CheckInputIsPod.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cms.Wrappers.CheckInputIsPod.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cms.Wrappers.CheckInputIsPod.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.Wrappers.CheckInputIsPod
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Cms.CheckInputIsPod.Mediator>
    {
        [Theory]
        [MemberData(nameof(CardNumber.InFlowInvalidData), MemberType = typeof(CardNumber))]
        public async Task MediateInFlow_InvalidCardNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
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
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataWhenCardNumberIsInPodFormat_Success(InputTest inputTest)
        {
            await CommonActions(inputTest, "pasargad");
            Assert.Equal(Consts.OutputContentType, DispatcherMessage.ContentType);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            await CommonActions(inputTest, "sapah");
            Assert.Equal(Consts.OutputContentType, DispatcherMessage.ContentType);
        }


        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.UnSuccessModelWrongCardNumber), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_InvalidDataWhenCardNumberIsWrongLength_ThrowsException(InputTest inputTest)
        {
            try
            {
                await CommonActions(inputTest, "pasargad");
                Assert.False(true);
            }
            catch (Exception exception)
            {
                Assert.Equal(Consts.OutputContentType, DispatcherMessage.ContentType);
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
        [MemberData(nameof(BaseRequestModelBuilder.UnSuccessModelNotPodFormat), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_InvalidDataNotPodFormat_ThrowsException(InputTest inputTest)
        {
            await CommonActions(inputTest, "pasargad");
            Assert.NotEqual(DispatcherMessage.MediadtorEndPoints[1], DispatcherMessage.ApiOptions["PodCmsUrl"]);
        }

        private async Task CommonActions(InputTest inputTest, string bankName)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            DispatcherMessage.ApiOptions.Add(Consts.BankName, bankName);
            DispatcherMessage.ApiOptions.Add(Consts.PodProductList, "15,45");
            DispatcherMessage.ApiOptions.Add(Consts.PodCmsUrl, RandomGenerator.StringMaker.Get());
            DispatcherMessage.MediadtorEndPoints.Add("");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
        }
    }
}
