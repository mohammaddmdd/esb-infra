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
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationOrder.Models;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Order.Models;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationOrder.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationOrder.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationOrder
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.CustomerActivation.Order.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.RequestHeaders.Add("accessToken", new string[] { "1234567" });
        }
        [Theory]
        [MemberData(nameof(CustomerNationalCodeInput.InvalidData), MemberType = typeof(CustomerNationalCodeInput))]
        public async Task MediateInFlow_GenerateInvalidCustomerNationalCodeInput_ThrowsException(InputTest inputTest) => await GenerateInvalid(inputTest);
        [Theory]
        [MemberData(nameof(OrganizationNationalCodeInput.InvalidData), MemberType = typeof(OrganizationNationalCodeInput))]
        public async Task MediateInFlow_GenerateInvalidOrganizationNationalCodeInput_ThrowsException(InputTest inputTest) => await GenerateInvalid(inputTest);
        [Theory]
        [MemberData(nameof(RequestTypeInput.InvalidData), MemberType = typeof(RequestTypeInput))]
        public async Task MediateInFlow_GenerateInvalidRequestTypeInput_ThrowsException(InputTest inputTest) => await GenerateInvalid(inputTest);
        [Theory]
        [MemberData(nameof(SigningStatusInput.InvalidData), MemberType = typeof(SigningStatusInput))]
        public async Task MediateInFlow_GenerateInvalidSigningStatusInput_ThrowsException(InputTest inputTest) => await GenerateInvalid(inputTest);
        [Theory]
        [MemberData(nameof(SignTokenTypeInput.InvalidData), MemberType = typeof(SignTokenTypeInput))]
        public async Task MediateInFlow_GenerateInvalidSignTokenTypeInput_ThrowsException(InputTest inputTest) => await GenerateInvalid(inputTest);
        [Theory]
        [MemberData(nameof(TokenTypeInput.InvalidData), MemberType = typeof(TokenTypeInput))]
        public async Task MediateInFlow_GenerateInvalidTokenTypeInput_ThrowsException(InputTest inputTest) => await GenerateInvalid(inputTest);
        [Theory]
        [MemberData(nameof(TransactionIdInput.InvalidData), MemberType = typeof(TransactionIdInput))]
        public async Task MediateInFlow_GenerateInvalidTransactionIdInput_ThrowsException(InputTest inputTest) => await GenerateInvalid(inputTest);
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            var actualBodyBytes = DispatcherMessage.GetExtraValue<byte[]>("REQUEST-MEDIATOR.PROXY.QUEUECALLESB")?.ConvertToString().JsonDeserialize<List<SearchCustomerByNumberInputRequest>>();
            var expectedBodyBytes = new List<OutputRequestTest> { OutputRequestTest.Create(string.Empty, inputTest.RequestBody.JsonDeserialize<InputRequestTest>().CustomerNationalCode) };
            expectedBodyBytes.Add(OutputRequestTest.Create(string.Empty, inputTest.RequestBody.JsonDeserialize<InputRequestTest>().OrganizationNationalCode));
            var compareResult = ObjectComparer.Compare(actualBodyBytes.OrderBy(x => x.NationalCode), expectedBodyBytes.OrderBy(x => x.NationalCode));
            Assert.Empty(compareResult);

        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModelEmptyOrganization_SuccessInflow(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            var inputReq = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            inputReq.OrganizationNationalCode = string.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            var actualBodyBytes = DispatcherMessage.GetExtraValue < byte[]>("REQUEST-MEDIATOR.PROXY.QUEUECALLESB")?.ConvertToString().JsonDeserialize<List<SearchCustomerByNumberInputRequest>>();
            Assert.Equal(1,actualBodyBytes.Count);
            var expectedBodyBytes = new List<OutputRequestTest> { OutputRequestTest.Create(string.Empty, inputTest.RequestBody.JsonDeserialize<InputRequestTest>().CustomerNationalCode) };

            expectedBodyBytes.Add(OutputRequestTest.Create(string.Empty, inputTest.RequestBody.JsonDeserialize<InputRequestTest>().OrganizationNationalCode));
            var compareResult = ObjectComparer.Compare(actualBodyBytes.OrderBy(x => x.NationalCode), expectedBodyBytes.OrderBy(x => x.NationalCode));
            Assert.Empty(compareResult);

        }

        private async Task GenerateInvalid(InputTest inputTest)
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
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Split("[")[0].Equals(errorPath));
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

    }
}
