using Newtonsoft.Json;
using System;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Xunit;
using Mediator.Pichak.CashingInquiry;
using Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Models;
using System.Threading.Tasks;
using FluentAssertions;
using Test.Unit.Shared.Resources;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Pichak.CashingInquiry
{
    public class MediateInFlow : MediatorInitializer<Mediator.Pichak.CashingInquiry.Mediator>
    {

        #region InvalidMethods

        [Theory]
        [MemberData(nameof(SayadIdProperty.InvalidTheory), MemberType = typeof(SayadIdProperty))]
        public async Task MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(SerialNoProperty.InvalidTheory), MemberType = typeof(SerialNoProperty))]
        public async Task MediateInFlow_GenerateInvalidSerialNo_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(FromIbanProperty.InvalidTheory), MemberType = typeof(FromIbanProperty))]
        public async Task MediateInFlow_GenerateInvalidFromIban_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(CashingAmountProperty.InvalidTheory), MemberType = typeof(CashingAmountProperty))]
        public async Task MediateInFlow_GenerateInvalidCashingAmount_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(CashingDueDateProperty.InvalidTheory), MemberType = typeof(CashingDueDateProperty))]
        public async Task MediateInFlow_GenerateInvalidCashingDueDate_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(ChequeTypeProperty.InvalidTheory), MemberType = typeof(ChequeTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidChequeType_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(ChequeMediaProperty.InvalidTheory), MemberType = typeof(ChequeMediaProperty))]
        public async Task MediateInFlow_GenerateInvalidChequeMedia_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(RequestDateProperty.InvalidTheory), MemberType = typeof(RequestDateProperty))]
        public async Task MediateInFlow_GenerateInvalidRequestDate_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(CashierBankCodeProperty.InvalidTheory), MemberType = typeof(CashierBankCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidCashierBankCode_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(CashierBranchCodeProperty.InvalidTheory), MemberType = typeof(CashierBranchCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidCashierBranchCode_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        [Theory]
        [MemberData(nameof(HolderProperty.InvalidTheory), MemberType = typeof(HolderProperty))]
        public async Task MediateInFlow_GenerateInvalidHolderProperty_ThrowsException(InputTest inputTest) => ExecuteInvalid(inputTest);

        #endregion

        [Theory]
        [MemberData(nameof(RequestModelBuilder.SuccessfullyTheory), MemberType = typeof(RequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
            {
                inputRequest = inputTest.RequestBody;
            }

            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", RandomGenerator.StringMaker.Get(10));
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var input = JsonConvert.DeserializeObject<RequestModel>(inputRequest);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            var expected = OutputRequestModelBuilder.Create(input);
            actual.Should().BeEquivalentTo(expected);

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("x-jws-signature"));
        }

        #region PrivateMethods
        private async Task ExecuteInvalid(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));

                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                Assert.Contains(actual.ErrorList, e => e.ParamPath == errorPath);
            }
        }
        #endregion
    }
}
