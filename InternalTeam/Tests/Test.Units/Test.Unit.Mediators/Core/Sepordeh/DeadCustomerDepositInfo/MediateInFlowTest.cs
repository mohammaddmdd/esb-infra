using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.DeadCustomerDepositInfo.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.DeadCustomerDepositInfo.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.Sepordeh.DeadCustomerDepositInfo.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.DeadCustomerDepositInfo
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.DeadCustomerDepositInfo.Mediator>
    {
        public MediateInFlowTest()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { "CoreHttpUsecaseRunnerUsername", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerPassword", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerIP", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerCurrentBranch", RandomGenerator.StringMaker.GetNumeric(3) }
            };
        }

        private async Task RunTestWithInvalidInput(InputTest inputTest)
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
                    Assert.Contains(actual.ErrorList, error => error.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(error => error.Code).Intersect(inputTest.RsCode));
            }
        }

        private async Task RunTestWithValidInput(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            var actual = await DispatcherMessage.X_Www_Form_Urlencoded_Content.XmlDeserialize<CoreRequestModel>();
            var expected = inputTest.RequestBody.JsonDeserialize<InputRequestModelTest>();

            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Usecases.Username);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Usecases.Password);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Usecases.Ip);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Usecases.CurrentBranch);
            Assert.Equal(expected.NationalCode, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "nationalCode").Value);
            Assert.Equal(expected.Date, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "date").Value);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
        }

        [Theory]
        [MemberData(nameof(NationalCode.InFlowInvalidData), MemberType = typeof(NationalCode))]
        public async Task MediateInFlow_InvalidNationalCode_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(Date.InFlowInvalidData), MemberType = typeof(Date))]
        public async Task MediateInFlow_InvalidDate_ThrowsException(InputTest inputTest)
        {
            await RunTestWithInvalidInput(inputTest);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            await RunTestWithValidInput(inputTest);
        }
    }
}
