using Xunit;
using System;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryUnblockResult.RequestModelBuilder;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryUnblockResult.Models;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryUnblockResult
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.In.Ahkam.AccountInquiry.Unblock.Result.Mediator>
    {
        public MediateInFlow()
        {
            FillOptionsData();
            DispatcherMessage.MediatorNamespaces[0] = "MEDIATOR.EX.IN.AHKAM.ACCOUNTINQUIRY.UNBLOCK.RESULT";
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidAccountInfoResponse_ThrowsException()
        {
            try
            {
                DispatcherMessage.SetExtraValue("AccountInfoResponse", string.Empty);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                Assert.Equal(0, actual.RsCode);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidStatusCode_ThrowsException()
        {
            try
            {
                DispatcherMessage.IsSuccessStatusCode = false;
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                Assert.Equal(0, actual.RsCode);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue("AccountInfoResponse", inputTest.RequestBody);
            //DispatcherMessage.MediatorNamespaces.Clear();
            //DispatcherMessage.MediatorNamespaces.Add("MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.UNBLOCK.RESULT");

            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequest>().ToString();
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

            //var expectedRequestData = OutputRequest.CreateSuccessful(inputRequest);

            DispatcherMessage.SetExtraValue($"REQUEST-{DispatcherMessage.GetMediatorName()}", inputRequest);

            //DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            //var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequest>();
            //var expectedRequestData = OutputRequest.CreateSuccessful(inputRequest);
            // var inquiryActual = DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.AHKAM.ACCOUNTINQUIRY.UNBLOCK.RESULT");
            //var actual = inquiryActual.JsonDeserialize<OutputRequest>();
            //Assert.NotEmpty(inquiryActual);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            //actual.Should().BeEquivalentTo(expectedRequestData);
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