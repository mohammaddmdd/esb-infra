using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegisterOrder.Models;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegisterOrder.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegisterOrder.Builders.RequestModelBuilder.Properties;


namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegisterOrder
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Wallet.ChargeRegister.Order.Mediator>
    {
        public MediateInFlow()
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

        [Theory]
        [MemberData(nameof(NationalCodeInputModels.InvalidModels), MemberType = typeof(NationalCodeInputModels))]
        public async Task MediateInFlow_GenerateInvalidNationalCode_ThrowsException(InputTest inputTest) => await HandleException(inputTest);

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

            Assert.NotEmpty(DispatcherMessage.BodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.NotEmpty(DispatcherMessage.GetExtraValue<string>("NationalId"));
        }

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions.Add("Ex-Wallet-HostKey", "1040,1050");
        }

        #endregion
    }
}
