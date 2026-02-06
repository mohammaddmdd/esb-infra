using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Wallet.ChargeRegister.Models;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Models;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegister
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Wallet.ChargeRegister.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(HostKeyInputModels.InvalidModels), MemberType = typeof(HostKeyInputModels))]
        public async Task MediateInFlow_GenerateInvalidHostKey_ThrowsException(InputTest inputTest) => await HandleException(inputTest);

        [Theory]
        [MemberData(nameof(AmountInputModels.InvalidModels), MemberType = typeof(AmountInputModels))]
        public async Task MediateInFlow_GenerateInvalidAmount_ThrowsException(InputTest inputTest) => await HandleException(inputTest);

        [Theory]
        [MemberData(nameof(DepositeNoInputModels.InvalidModels), MemberType = typeof(DepositeNoInputModels))]
        public async Task MediateInFlow_GenerateInvalidDepositeNo_ThrowsException(InputTest inputTest) => await HandleException(inputTest);

        [Theory]
        [MemberData(nameof(DescriptionInputModels.InvalidModels), MemberType = typeof(DescriptionInputModels))]
        public async Task MediateInFlow_GenerateInvalidDescription_ThrowsException(InputTest inputTest) => await HandleException(inputTest);

        [Theory]
        [MemberData(nameof(PersonalWalletAccountNoInputModels.InvalidModels), MemberType = typeof(PersonalWalletAccountNoInputModels))]
        public async Task MediateInFlow_GenerateInvalidPersonalWalletAccountNo_ThrowsException(InputTest inputTest) => await HandleException(inputTest);

        [Theory]
        [MemberData(nameof(RequestNoInputModels.InvalidModels), MemberType = typeof(RequestNoInputModels))]
        public async Task MediateInFlow_GenerateInvalidRequestNo_ThrowsException(InputTest inputTest) => await HandleException(inputTest);

        private async Task HandleException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(DepositeNoInputModels.ValidModels), MemberType = typeof(DepositeNoInputModels))]
        public async Task MediateInFlow_GenerateValidDepositNo_SuccessInflow(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(DescriptionInputModels.ValidModels), MemberType = typeof(DescriptionInputModels))]
        public async Task MediateInFlow_GenerateValidDescription_SuccessInflow(InputTest inputTest) => await CreateSuccess(inputTest);

        private async Task CreateSuccess(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestTest>();
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(DispatcherMessage.GetExtraValue<string>("TokenWallet"), DispatcherMessage.RequestHeaders["Authorization"].FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["Ex-Wallet-AcceptVersion"], DispatcherMessage.RequestHeaders["Accept-Version"].FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["Ex-Wallet-HostSignature"], DispatcherMessage.RequestHeaders["HostSignature"].FirstOrDefault());
            Assert.Equal("Application/json", DispatcherMessage.RequestHeaders["Content-Type"].FirstOrDefault());
            Assert.Equal(inputRequest.HostKey, DispatcherMessage.RequestHeaders["HostKey"].FirstOrDefault());
            var actualBodyBytes = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();

            var expectedBodyBytes = OutputRequestTest.Create(inputRequest);
            var compareResult = ObjectComparer.Compare(actualBodyBytes, expectedBodyBytes);
            Assert.Empty(compareResult);
        }


        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions.Add("Ex-Wallet-HostSignature", "");
            DispatcherMessage.ApiOptions.Add("Ex-Wallet-AcceptVersion", "2");
            DispatcherMessage.ApiOptions.Add("Ex-Wallet-HostKey", "1040,1050");
            DispatcherMessage.SetExtraValue("TokenWallet", RandomGenerator.StringMaker.Get());
        }

        #endregion
    }
}
