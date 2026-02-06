using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Safteh.DeleteRequest.Calculator.Models;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequestCalculator.Shared;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequestCalculator.Models;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequestCalculator.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Cbi.Simata.DeleteRequestCalculator
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Safteh.DeleteRequest.Calculator.Mediator>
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

                DispatcherMessage.SetExtraValue($"{MediatorConstTest.Response}-{MediatorConstTest.BankSign}", RandomGenerator.StringMaker.Get());

                DispatcherMessage.BodyBytes = inputRequest.ConvertToBytes();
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
        public async Task MediateInFlow_GenerateValidModelWithUnsuccessBankSign_ThrowException(InputTest inputTest)
        {
            try
            {
                var inputRequest = $@"";
                if (string.IsNullOrWhiteSpace(inputRequest))
                    inputRequest = inputTest.RequestBody;
                var bankSign = BankSignInputRequestTest.CreateUnsuccess();
                DispatcherMessage.SetExtraValue($"{MediatorConstTest.Response}-{MediatorConstTest.BankSign}", bankSign.ToJson());

                DispatcherMessage.BodyBytes = inputRequest.ConvertToBytes();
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
                var bankSign = BankSignInputRequestTest.CreateSuccess();
                bankSign.ResultData = null;
                DispatcherMessage.SetExtraValue($"{MediatorConstTest.Response}-{MediatorConstTest.BankSign}", bankSign.ToJson());
                DispatcherMessage.BodyBytes = inputRequest.ConvertToBytes();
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
            var bankSign = BankSignInputRequestTest.CreateSuccess();
            DispatcherMessage.SetExtraValue($"{MediatorConstTest.Response}-{MediatorConstTest.BankSign}", bankSign.ToJson());
            DispatcherMessage.BodyBytes = inputRequest.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
            var outputRequestExpected = OutputRequestTest.Create(input, bankSign?.ResultData);
            var outputRequestActual = DispatcherMessage.GetExtraValue<string>($"{MediatorConstTest.Request}-{MediatorConstTest.DeleteRequestMediatorName}")?.JsonDeserialize<OutputRequest>();
            var response = ObjectComparer.Compare(outputRequestActual, outputRequestExpected);
            Assert.True(!response.Any());
        }
    }
}
