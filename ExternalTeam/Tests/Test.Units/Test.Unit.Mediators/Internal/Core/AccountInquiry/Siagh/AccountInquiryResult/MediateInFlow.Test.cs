using Xunit;
using System;
using Newtonsoft.Json;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Mediator.Ex.In.Ahkam.AccountInquiry.Result.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.In.Ahkam.AccountInquiry.Result.Models;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryResult.Models;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryResult.Builders.RequestModelBuilder;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryResult
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.In.Ahkam.AccountInquiry.Result.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_Success(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
            {
                inputRequest = inputTest.RequestBody;
            }
            DispatcherMessage.SetExtraValue($"{AccountInquiryEndConsts.Response}_{AccountInquiryEndConsts.InquiryResultMediatorName}", inputRequest);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpoint = DispatcherMessage.EndPointResponse;
            var actual = endpoint.JsonDeserialize<SuccessResult>();
            var internalAccountInquiry = inputRequest.JsonDeserialize<InternalAccountInquiryTest>();
            var expected = SuccessResultTest.Create(internalAccountInquiry);
            Assert.NotEmpty(endpoint);
            Assert.Equal(AccountInquiryEndConsts.JsonContentType, DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.NotEmpty(DispatcherMessage.GetExtraValue<string>($"{AccountInquiryEndConsts.Request}-{AccountInquiryEndConsts.CalculateResultMediator}"));
            Assert.Equal(expected.ToJson(), DispatcherMessage.GetExtraValue<string>($"{AccountInquiryEndConsts.Request}-{AccountInquiryEndConsts.CalculateResultMediator}"));
            Assert.Equal(expected.AccountStatus, actual.AccountStatus);
            Assert.Equal(expected.AvailableBalance, actual.AvailableBalance);
            Assert.Equal(expected.TotalBalance, actual.TotalBalance);
            Assert.NotNull(actual.Persons);
            var actualPeople = actual.Persons;
            var expectedPeople = expected.Persons;
            Assert.Equal(expectedPeople.Count, actualPeople.Count);
            Assert.Equal(expectedPeople[0].PersonCode, actualPeople[0].PersonCode);
            Assert.Equal(expectedPeople[0].PersonType, actualPeople[0].PersonType);
            Assert.Equal(expectedPeople[0].LastName, actualPeople[0].LastName);
            Assert.Equal(expectedPeople[0].FirstName, actualPeople[0].FirstName);
            actualPeople.Should().BeEquivalentTo(expectedPeople);
            actual.Should().BeEquivalentTo(expected);
        }
        [Fact]
        public async Task MediateInFlow_SetNullInExtra_ThrowsException()
        {
            try
            {
                DispatcherMessage.SetExtraValue($"{AccountInquiryEndConsts.Response}_{AccountInquiryEndConsts.InquiryResultMediatorName}", string.Empty);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var mediatorException = (MediatorException)ex;
                var resultMessage = await RequestManager.GetResultMessageByRsCode((int)RsCodeType.ErrorInProcessingBankTransaction);
                Assert.Equal(resultMessage.FaMessage, mediatorException.Message);
                Assert.Equal((int)RsCodeType.UnknownError, mediatorException.RsCode);
            }
        }
        [Fact]
        public async Task MediateInFlow_SetBadDataInExtra_ThrowsException()
        {
            try
            {
                DispatcherMessage.SetExtraValue($"{AccountInquiryEndConsts.Response}_{AccountInquiryEndConsts.InquiryResultMediatorName}", RandomGenerator.StringMaker.Get());
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal((int)RsCodeType.WrongInputParameters, actual.RsCode);
            }
        }
    }
}
