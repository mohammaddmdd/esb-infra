using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Topup.Ebtekar.Reserve.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Models;
using Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Builders.RequestModelBuilder;
using Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Builders.RequestModelBuilder.Properties;


namespace Test.Unit.Mediators.TopUp.Ebtekar.Reserve
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Topup.Ebtekar.Reserve.Mediator>
    {
        public MediateInFlowTest()
        {
            GenerateApiOptions();
        }

        #region INVALID INPUTS

        [Theory]
        [MemberData(nameof(PhoneNumberInput.InvalidModels), MemberType = typeof(PhoneNumberInput))]
        public async Task MediateInFlow_GenerateInvalidPhoneNumberInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(AmountInput.InvalidModels), MemberType = typeof(AmountInput))]
        public async Task MediateInFlow_GenerateInvalidAmountInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(OperatorInput.InvalidModels), MemberType = typeof(OperatorInput))]
        public async Task MediateInFlow_GenerateInvalidOperatorInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(ChargeTypeInput.InvalidModels), MemberType = typeof(ChargeTypeInput))]
        public async Task MediateInFlow_GenerateInvalidChargeTypeInput_ThrowsException(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        #endregion

        #region VALID INPUTS

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest) => await GenerateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ExtSaleIDInput.ValidModels), MemberType = typeof(ExtSaleIDInput))]
        public async Task MediateInFlow_GenerateValidExtSaleIDInput_Success(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(SaleDescriptionInput.ValidModels), MemberType = typeof(SaleDescriptionInput))]
        public async Task MediateInFlow_GenerateValidSaleDescriptionInput_Success(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(CardNoInput.ValidModels), MemberType = typeof(CardNoInput))]
        public async Task MediateInFlow_GenerateValidCardNoInput_Success(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(CardTypeInput.ValidModels), MemberType = typeof(CardTypeInput))]
        public async Task MediateInFlow_GenerateValidExtCardTypeInput_Success(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        [Theory]
        [MemberData(nameof(ChannelIDInput.ValidModels), MemberType = typeof(ChannelIDInput))]
        public async Task MediateInFlow_GenerateValidChannelIDInput_Success(InputTest inputTest) => await GenerateUnsuccess(inputTest);

        #endregion

        #region PRIVATE METHODS

        private void GenerateApiOptions()
        {            
            DispatcherMessage.SetExtraValue("TopupEbtekarToken", $"bearer {RandomGenerator.StringMaker.Get()}");
        }

        private async Task GenerateUnsuccess(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {

                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponseWithValue>();
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        private async Task GenerateSuccess(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var authorization = $"{DispatcherMessage.GetExtraValue<string>("TopupEbtekarToken")}";
            Assert.Equal(authorization,DispatcherMessage.RequestHeaders["Authorization"].FirstOrDefault());
            Assert.Equal("application/json",DispatcherMessage.RequestHeaders["Content-Type"].FirstOrDefault());

            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Content-Type"));
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);

            var actualOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var expectedOutputRequest = OutputRequestTest.Set(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);
            Assert.Empty(compareResult);
        }

        #endregion
    }
}
