using Mediator.Cms.IssueNewCard.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.CheckInputIsPod.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.CheckInputIsPod.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.CheckInputIsPod
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.CheckInputIsPod.Mediator>
    {
        public MediateInFlowTest()
        {
            DispatcherMessage.ApiOptions["BankName"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Esb-In-MediatorsUsingCheckIsPod"] = RandomGenerator.StringMaker.Get();
        }


        [Theory]
        [MemberData(nameof(OptionalDepositNumber.InFlowValidData), MemberType = typeof(OptionalDepositNumber))]
        public async Task MediateInFlow_ValidDataWithNullDepositNumber_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalIban.InFlowValidData), MemberType = typeof(OptionalIban))]
        public async Task MediateInFlow_ValidDataWithNullIban_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_InValidDataWithTwoValue_UnSuccess(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.NumberOfParametersExeeded.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.UnSuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_InValidDataWithoutAnyValue_UnSuccess(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        #region Private Method
        private async Task Assertions(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Get, DispatcherMessage.HttpMethod);
        }
        #endregion
    }
}
