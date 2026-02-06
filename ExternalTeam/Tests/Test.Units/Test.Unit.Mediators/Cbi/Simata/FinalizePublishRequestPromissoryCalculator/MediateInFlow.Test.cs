using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Shares;
using Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Models;
using Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissoryCalculator.Shared;
using Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissoryCalculator.Models;
using Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissoryCalculator.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissoryCalculator
{
    [Trait("Safteh", "FinalizePublishRequestPromissoryCalculator")]
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModelWithInvalidExtra_ThrowException(InputTest inputTest)
        {
            try
            {
                var inputRequest = $@"";
                if (string.IsNullOrWhiteSpace(inputRequest))
                    inputRequest = inputTest.RequestBody;

                DispatcherMessage.SetExtraValue($"{MediatorConstTest.Response}-{MediatorConstTest.BankSignMediator}", RandomGenerator.StringMaker.Get());

                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.False(actual.IsSuccess);
                Assert.Equal((int)RsCodeTypeTest.WrongInputParameters, actual.RsCode);
            }

        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModelWithUnsuccessBookSign_ThrowException(InputTest inputTest)
        {
            try
            {
                var inputRequest = $@"";
                if (string.IsNullOrWhiteSpace(inputRequest))
                    inputRequest = inputTest.RequestBody;
                var bookSign = BankSignInputRequestTest.CreateUnsuccess();
                DispatcherMessage.SetExtraValue($"{MediatorConstTest.Response}-{MediatorConstTest.BankSignMediator}", bookSign.ToJson());

                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.False(actual.IsSuccess);
                Assert.Equal((int)RsCodeTypeTest.ProblemInBankSignatureTryAgainFewMinutes, actual.RsCode);
            }

        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModelWithNullResultData_ThrowException(InputTest inputTest)
        {
            try
            {
                var inputRequest = $@"";
                if (string.IsNullOrWhiteSpace(inputRequest))
                    inputRequest = inputTest.RequestBody;
                var input = inputRequest.JsonDeserialize<InputRequestTest>();
                var bookSign = BankSignInputRequestTest.CreateSuccess();
                bookSign.ResultData = null;
                DispatcherMessage.SetExtraValue($"{MediatorConstTest.Response}-{MediatorConstTest.BankSignMediator}", bookSign.ToJson());
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.False(actual.IsSuccess);
                Assert.Equal((int)RsCodeTypeTest.InvalidServerResponse, actual.RsCode);
            }

        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_CreateValidData(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;
            var input = inputRequest.JsonDeserialize<InputRequestTest>();
            var bookSign = BankSignInputRequestTest.CreateSuccess();
            DispatcherMessage.SetExtraValue($"{MediatorConstTest.Response}-{MediatorConstTest.BankSignMediator}", bookSign.ToJson());
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
            var outputRequestExpected = OutputRequestTest.Create(input, bookSign?.ResultData);
            var outputRequestActual = DispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{MediatorConst.FinalizePublishRequestPromissoryMediator}").JsonDeserialize<OutputRequest>();
            var response = ObjectComparer.Compare(outputRequestActual, outputRequestExpected);
            Assert.True(!response.Any());
        }
    }
}
