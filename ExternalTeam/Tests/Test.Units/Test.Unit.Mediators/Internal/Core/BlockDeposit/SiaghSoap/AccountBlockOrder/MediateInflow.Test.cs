using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;
using Mediator.Ex.In.Ahkam.AccountBlock.Order.Shared;
using FluentAssertions;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Helpers;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Builders.RequestModelBuilder;
using Test.Unit.Shared.Generators;
using Newtonsoft.Json;
using System.Linq;

namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.In.Ahkam.AccountBlock.Order.Mediator>
    {

        public MediateInFlowTest()
        {
            AddApiOptions(DispatcherMessage);
        }

        [Theory]
        [MemberData(nameof(Organization.InvalidModel), MemberType = typeof(Organization))]
        public async Task MediateInFlow_GenerateInvalidOrganization_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal((int)AhkamRsCodeType.InvalidOrganization, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(LetterNumber.InvalidModel), MemberType = typeof(LetterNumber))]
        public async Task MediateInFlow_GenerateInvalidLetterNumber_ThrowsException(InputTest inputTest)
        {            
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal((int)AhkamRsCodeType.InvalidLetterNumber, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(PersonType.InvalidModel), MemberType = typeof(PersonType))]
        public async Task MediateInFlow_GenerateInvalidPersonType_ThrowsException(InputTest inputTest)
        {            
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal((int)AhkamRsCodeType.InvalidPersonType, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(IsReal.InvalidModel), MemberType = typeof(IsReal))]
        public async Task MediateInFlow_GenerateInvalidIsReal_ThrowsException(InputTest inputTest)
        {            
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal((int)AhkamRsCodeType.UnknownError, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(AccountNumber.InvalidModel), MemberType = typeof(AccountNumber))]
        public async Task MediateInFlow_GenerateInvalidAccountNumber_ThrowsException(InputTest inputTest)
        {            
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal((int)AhkamRsCodeType.TheShebaNumberIsInvalid, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(BlockAmount.InvalidModel), MemberType = typeof(BlockAmount))]
        public async Task MediateInFlow_GenerateInvalidBlockAmount_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal((int)inputTest.ExtraData.FirstOrDefault(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(DueDate.InvalidModel), MemberType = typeof(DueDate))]
        public async Task MediateInFlow_GenerateInvalidDueDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal((int)inputTest.ExtraData.FirstOrDefault(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var internalActual = DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT");
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.BLOCK.RESULT"));
            Assert.NotEmpty(internalActual);

            var actual = internalActual.JsonDeserialize<OutputRequest>();
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequest>();
            var expectedValue = RequestModelBuilder.Create(inputRequest);
            actual.Should().BeEquivalentTo(expectedValue);
        }

        #region PRIVATE METHODS
        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            DispatcherMessage.ApiOptions[AhkamConsts.ExAhkamOrganization] = "1,2";
            dispatcherMessage.ApiOptions["BankId"] = "057";
            dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-LetterTitle"] = RandomGenerator.StringMaker.Get();
            dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-Haspassword"] = RandomGenerator.BoolMaker.Get().ToSafeString();
            dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-LetterCause"] = RandomGenerator.StringMaker.Get();
            dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-SwiftCode"] = RandomGenerator.StringMaker.Get();
            dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-LetterContext"] = RandomGenerator.StringMaker.Get();
            dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-ContextImage"] = RandomGenerator.StringMaker.Get();
            dispatcherMessage.ApiOptions["Ex-AccountBlockOrder-Password"] = RandomGenerator.StringMaker.Get();
        }
        #endregion
    }
}
