using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.Deactivation.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Chakad.Deactivation.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.Deactivation.Shared;
using Test.Unit.Mediators.Cbi.Chakad.Deactivation.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.Deactivation.Models;
using Test.Unit.Shared.Helpers;
using Mediator.Ex.Chakad.Deactivation.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.Deactivation
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.Deactivation.Mediator>
    {
        #region InvalidTheories

        [Theory, MemberData(nameof(Customer.InvalidTheories), MemberType = typeof(Customer))]
        public async Task MediateInFlow_GenerateInvalidCustomer_ThrowsException(InputTest inputTest) => await ExecuteNotValidTheory(inputTest);

        [Theory, MemberData(nameof(BankCode.InvalidTheories), MemberType = typeof(BankCode))]
        public async Task MediateInFlow_GenerateInvalidBankCode_ThrowsException(InputTest inputTest) => await ExecuteNotValidTheory(inputTest);

        [Theory, MemberData(nameof(CustomerIdCode.InvalidTheories), MemberType = typeof(CustomerIdCode))]
        public async Task MediateInFlow_GenerateInvalidCustomerIdCode_ThrowsException(InputTest inputTest) => await ExecuteNotValidTheory(inputTest);

        [Theory, MemberData(nameof(CustomerIdType.InvalidTheories), MemberType = typeof(CustomerIdType))]
        public async Task MediateInFlow_GenerateInvalidCustomerIdType_ThrowsException(InputTest inputTest) => await ExecuteNotValidTheory(inputTest);

        [Theory, MemberData(nameof(OrganizationIdCode.InvalidTheories), MemberType = typeof(CustomerShahabId))]
        public async Task MediateInFlow_GenerateInvalidCustomerShahabId_ThrowsException(InputTest inputTest) => await ExecuteNotValidTheory(inputTest);

        [Theory, MemberData(nameof(OrganizationIdCode.InvalidTheories), MemberType = typeof(OrganizationIdCode))]
        public async Task MediateInFlow_GenerateInvalidOrganizationIdCode_ThrowsException(InputTest inputTest) => await ExecuteNotValidTheory(inputTest);

        [Theory, MemberData(nameof(OrganizationIdType.InvalidTheories), MemberType = typeof(OrganizationIdType))]
        public async Task MediateInFlow_GenerateInvalidOrganizationIdType_ThrowsException(InputTest inputTest) => await ExecuteNotValidTheory(inputTest);

        [Theory, MemberData(nameof(OrganizationShahabId.InvalidTheories), MemberType = typeof(OrganizationShahabId))]
        public async Task MediateInFlow_GenerateInvalidOrganizationShahabId_ThrowsException(InputTest inputTest) => await ExecuteNotValidTheory(inputTest);

        [Theory, MemberData(nameof(LegalStamp.InvalidTheories), MemberType = typeof(LegalStamp))]
        public async Task MediateInFlow_GenerateInvalidLegalStamp_ThrowsException(InputTest inputTest) => await ExecuteNotValidTheory(inputTest);

        [Theory, MemberData(nameof(RequestDateTime.InvalidTheories), MemberType = typeof(RequestDateTime))]
        public async Task MediateInFlow_GenerateInvalidRequestDateTime_ThrowsException(InputTest inputTest) => await ExecuteNotValidTheory(inputTest);

        [Theory, MemberData(nameof(TokenType.InvalidTheories), MemberType = typeof(TokenType))]
        public async Task MediateInFlow_GenerateInvalidTokenType_ThrowsException(InputTest inputTest) => await ExecuteNotValidTheory(inputTest);

        #endregion


        #region ValidTheories
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest) => ExecuteValidTheory(inputTest);

        [Theory, MemberData(nameof(BaseRequestModelBuilder.NullOrganizationSuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_EmptyOrganizationSuccessfulRequest_Successfull(InputTest inputTest) => ExecuteValidTheory(inputTest);

        #endregion

        #region PrivateMethods
        private async Task ExecuteNotValidTheory(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(DeactivationTestConst.ApplicationJson, DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                foreach (var code in inputTest.RsCode)
                {
                    Assert.Contains(code, actual.ErrorList.Select(e => e.Code));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);

                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                Assert.Contains(errorPath, actual.ErrorList.Select(e => e.ParamPath));
            }
        }
        private async Task ExecuteValidTheory(InputTest inputTest)
        {
            ApiOptionsProvider();
            DispatcherMessage.SetExtraValue(DeactivationTestConst.ChakadSignHeaderPayload, RandomGenerator.StringMaker.Get());
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(DeactivationTestConst.ApplicationJson, DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == DeactivationTestConst.XJwsSignature).Value.First());
            Assert.Equal(CreateAuthorization(), DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == DeactivationTestConst.Authorization).Value.First());

            var expected = OutputRequestTest.Set(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }
        private void ApiOptionsProvider()
        {
            ApiOptionHelper.AddOptions(DispatcherMessage, new Dictionary<string, string>
            {
                { DeactivationTestConst.Certificate, DeactivationTestConst.CertificateValue },
                { DeactivationTestConst.Username, DeactivationTestConst.UsernameValue },
                { DeactivationTestConst.Password, DeactivationTestConst.PasswordValue },
            });
        }
        private string CreateAuthorization()
        {
            var auth = $"{DeactivationTestConst.UsernameValue}:{DeactivationTestConst.PasswordValue}";
            return $"{DeactivationTestConst.AuthorizationType} {Convert.ToBase64String(auth.ConvertToBytes())}";
        }
        #endregion
    }
}
