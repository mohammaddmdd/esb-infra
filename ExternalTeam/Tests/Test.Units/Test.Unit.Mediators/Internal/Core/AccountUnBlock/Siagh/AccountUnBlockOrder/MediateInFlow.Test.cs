using Xunit;
using System;
using System.Text;
using Newtonsoft.Json;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockOrder.Models;
using Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockOrder.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockOrder.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockOrder
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.In.Ahkam.AccountUnBlock.Order.Mediator>
    {
        #region Constructor

        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        #endregion  

        //[Theory]
        //[MemberData(nameof(Organization.InvalidModel), MemberType = typeof(Organization))]
        //public async Task MediateInFlow_GenerateInvalidOrganization_ThrowsException(InputTest inputTest)
        //{
        //    try
        //    {
        //        DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
        //        await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
        //    }
        //    catch (Exception ex)
        //    {
        //        var resultMessage = await RequestManager.GetThirdPartyResultMessages("Ahkam", "1");
        //        await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
        //        var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
        //        Assert.False(actual.IsSuccess);
        //        Assert.Equal(1, actual.RsCode);
        //        Assert.Equal(resultMessage.FaMessage, actual.Message);
        //    }
        //}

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
                Assert.Equal(3, actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(BlockLetterNumber.InvalidModel), MemberType = typeof(BlockLetterNumber))]
        public async Task MediateInFlow_GenerateInvalidBlockLetterNumber_ThrowsException(InputTest inputTest)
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
                Assert.Equal(2, actual.RsCode);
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
                var resultMessage = await RequestManager.GetThirdPartyResultMessages("Ahkam", "0");
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                Assert.Equal(0, actual.RsCode);
                Assert.Equal(resultMessage.FaMessage, actual.Message);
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
                var mediatorException = (MediatorException)ex;
                var resultMessage = await RequestManager.GetThirdPartyResultMessages("Ahkam", "2");
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                Assert.Equal(2, actual.RsCode);
                Assert.Equal(resultMessage.FaMessage, mediatorException.Message);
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
                var mediatorException = (MediatorException)ex;
                var resultMessage = await RequestManager.GetThirdPartyResultMessages("Ahkam", "16");
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(16, actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(resultMessage.FaMessage, mediatorException.Message);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessfulInflow(InputTest inputTest)
        {
            var strRequest = @"";
            if (string.IsNullOrWhiteSpace(strRequest))
                strRequest = inputTest.RequestBody;

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(strRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequest>();
            var expectedRequestData = OutputRequest.CreateSuccessful(inputRequest);
            var inquiryActual = DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.UNBLOCK.RESULT");
            var actual = inquiryActual.JsonDeserialize<OutputRequest>();
            Assert.NotEmpty(inquiryActual);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            actual.Should().BeEquivalentTo(expectedRequestData);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.UNBLOCK.RESULT"));

        }

        #region Private Method

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions["BankId"] = "057";
            DispatcherMessage.ApiOptions["EdghamBankCodes"] = "KOWSAR";
            DispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-Organization"] = "1,2";
            DispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-Password"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-SwiftCode"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-LetterTitle"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-LetterCause"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-ContextImage"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-LetterContext"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Ex-AccountUnBlockOrder-Haspassword"] = RandomGenerator.BoolMaker.Get().ToSafeString();
        }

        #endregion
    }
}
