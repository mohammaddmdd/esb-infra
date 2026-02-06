using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Models;
using Mediator.Ex.Chakad.ChequeIssue.Order.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Builders;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Builders.RequestModelBuilder.Properties.InputGuarantorTestModels;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Builders.RequestModelBuilder.Properties.InputReceiverTestModels;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Builders.RequestModelBuilder.Properties.InputSignerTestModels;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.ChequeIssue.Order.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.RequestHeaders.Add("accessToken", new string[] { RandomGenerator.StringMaker.Get() });
        }

        [Theory]
        [MemberData(nameof(AccountOwnersNationalCodeTest.InvalidModel), MemberType = typeof(AccountOwnersNationalCodeTest))]
        public async Task MediateInFlow_GenerateInvalidAccountOwnersNationalCodeTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(AmountTest.InvalidModel), MemberType = typeof(AmountTest))]
        public async Task MediateInFlow_GenerateInvalidAmountTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(BankCodeTest.InvalidModel), MemberType = typeof(BankCodeTest))]
        public async Task MediateInFlow_GenerateInvalidBankCodeTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(BranchCodeTest.InvalidModel), MemberType = typeof(BranchCodeTest))]
        public async Task MediateInFlow_GenerateInvalidBranchCodeTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(CertificateProfileTypeIdTest.InvalidModel), MemberType = typeof(CertificateProfileTypeIdTest))]
        public async Task MediateInFlow_GenerateInvalidCertificateProfileTypeIdTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(ChequeMediaTest.InvalidModel), MemberType = typeof(ChequeMediaTest))]
        public async Task MediateInFlow_GenerateInvalidChequeMediaTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(ChequeTypeTest.InvalidModel), MemberType = typeof(ChequeTypeTest))]
        public async Task MediateInFlow_GenerateInvalidChequeTypeTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(CurrencyTest.InvalidModel), MemberType = typeof(CurrencyTest))]
        public async Task MediateInFlow_GenerateInvalidCurrencyTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(DescriptionTest.InvalidModel), MemberType = typeof(DescriptionTest))]
        public async Task MediateInFlow_GenerateInvalidDescriptionTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(DueDateTest.InvalidModel), MemberType = typeof(DueDateTest))]
        public async Task MediateInFlow_GenerateInvalidDueDateTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(FromIbanTest.InvalidModel), MemberType = typeof(FromIbanTest))]
        public async Task MediateInFlow_GenerateInvalidFromIbanTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(GuarantorsTest.InvalidModel), MemberType = typeof(GuarantorsTest))]
        public async Task MediateInFlow_GenerateInvalidGuarantorsTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(HolderTest.InvalidModel), MemberType = typeof(HolderTest))]
        public async Task MediateInFlow_GenerateInvalidHolderTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(OwnerTest.InvalidModel), MemberType = typeof(OwnerTest))]
        public async Task MediateInFlow_GenerateInvalidOwnerTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(ReceiversTest.InvalidModel), MemberType = typeof(ReceiversTest))]
        public async Task MediateInFlow_GenerateInvalidReceiversTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(RequestIdTest.InvalidModel), MemberType = typeof(RequestIdTest))]
        public async Task MediateInFlow_GenerateInvalidRequestIdTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(SayadIdTest.InvalidModel), MemberType = typeof(SayadIdTest))]
        public async Task MediateInFlow_GenerateInvalidSayadIdTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(SerialNoTest.InvalidModel), MemberType = typeof(SerialNoTest))]
        public async Task MediateInFlow_GenerateInvalidSerialNoTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(SeriesNoTest.InvalidModel), MemberType = typeof(SeriesNoTest))]
        public async Task MediateInFlow_GenerateInvalidSeriesNoTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(SignerNationalCodeTest.InvalidModel), MemberType = typeof(SignerNationalCodeTest))]
        public async Task MediateInFlow_GenerateInvalidSignerNationalCodeTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(SignerOrganizationNationalCodeTest.InvalidModel), MemberType = typeof(SignerOrganizationNationalCodeTest))]
        public async Task MediateInFlow_GenerateInvalidSignerOrganizationNationalCodeTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(SignersNationalCodelistTest.InvalidModel), MemberType = typeof(SignersNationalCodelistTest))]
        public async Task MediateInFlow_GenerateInvalidSignersNationalCodelistTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(SigningStatusTest.InvalidModel), MemberType = typeof(SigningStatusTest))]
        public async Task MediateInFlow_GenerateInvalidSigningStatusTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(SignTokenTypeTest.InvalidModel), MemberType = typeof(SignTokenTypeTest))]
        public async Task MediateInFlow_GenerateInvalidSignTokenTypeTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(ToIbanTest.InvalidModel), MemberType = typeof(ToIbanTest))]
        public async Task MediateInFlow_GenerateInvalidToIbanTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(InputGuarantorTestIdType.InvalidModel), MemberType = typeof(InputGuarantorTestIdType))]
        public async Task MediateInFlow_GenerateInvalidInputGuarantorTestIdType_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(InputGuarantorTestName.InvalidModel), MemberType = typeof(InputGuarantorTestName))]
        public async Task MediateInFlow_GenerateInvalidInputGuarantorTestName_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(InputGuarantorTestShahabId.InvalidModel), MemberType = typeof(InputGuarantorTestShahabId))]
        public async Task MediateInFlow_GenerateInvalidInputGuarantorTestShahabId_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(InputGuarantorTestIdCode.InvalidModel), MemberType = typeof(InputGuarantorTestIdCode))]
        public async Task MediateInFlow_GenerateInvalidInputGuarantorTestIdCode_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(InputReceiverTestIdType.InvalidModel), MemberType = typeof(InputReceiverTestIdType))]
        public async Task MediateInFlow_GenerateInvalidInputReceiverTestIdType_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(InputReceiverTestName.InvalidModel), MemberType = typeof(InputReceiverTestName))]
        public async Task MediateInFlow_GenerateInvalidInputReceiverTestName_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(InputReceiverTestShahabId.InvalidModel), MemberType = typeof(InputReceiverTestShahabId))]
        public async Task MediateInFlow_GenerateInvalidInputReceiverTestShahabId_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(InputReceiverTestIdCode.InvalidModel), MemberType = typeof(InputReceiverTestIdCode))]
        public async Task MediateInFlow_GenerateInvalidInputReceiverTestIdCode_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(InputSignerTestSignerLegalStamp.InvalidModel), MemberType = typeof(InputSignerTestSignerLegalStamp))]
        public async Task MediateInFlow_GenerateInvalidInputSignerTestSignerLegalStamp_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(InputSignerTestSignerNationalCode.InvalidModel), MemberType = typeof(InputSignerTestSignerNationalCode))]
        public async Task MediateInFlow_GenerateInvalidInputSignerTestSignerNationalCode_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(InputSignerTestSignGrantorNationalCode.InvalidModel), MemberType = typeof(InputSignerTestSignGrantorNationalCode))]
        public async Task MediateInFlow_GenerateInvalidInputSignerTestSignGrantorNationalCode_ThrowsException(InputTest inputTest) => await AssertException(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            var accessToken = DispatcherMessage.RequestHeaders["accessToken"].First();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(accessToken, DispatcherMessage.GetExtraValue<string>("Ex-ChequeIssue-AccessToken"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            var actualOutput = DispatcherMessage.GetExtraValue<byte[]>("REQUEST-MEDIATOR.PROXY.QUEUECALLESB")?.ConvertToString().JsonDeserialize<List<OutputRequest>>();
            var ncList = CreateNCList(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var expectedOutput = OutputRequestTest.Set(ncList);
            var compareResult = ObjectComparer.Compare(actualOutput.OrderBy(x => x.NationalCode), expectedOutput.OrderBy(x => x.NationalCode));
            Assert.Empty(compareResult);
        }

        #region PrivateMethods

        private async Task AssertException(InputTest inputTest)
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
                var errorName = errorPath.Split("].").LastOrDefault();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    Assert.Contains(actual.ErrorList, e => e.ParamName.Equals(errorName));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        public static List<string> CreateNCList(InputRequestTest inputRequest)
        {
            var nationalCodeList = new List<string>();

            nationalCodeList.AddRange(inputRequest.AccountOwnersNationalCode);
            inputRequest.SignersNationalCodelist.ForEach(n =>
            {
                nationalCodeList.Add(n.SignerNationalCode);
                if (!string.IsNullOrWhiteSpace(n.SignGrantorNationalCode))
                    nationalCodeList.Add(n.SignGrantorNationalCode);
            });

            nationalCodeList.Add(inputRequest.SignerNationalCode);

            if (!string.IsNullOrWhiteSpace(inputRequest.SignerOrganizationNationalCode))
                nationalCodeList.Add(inputRequest.SignerOrganizationNationalCode);

            return nationalCodeList.Distinct().ToList();
        }

        #endregion
    }
}
