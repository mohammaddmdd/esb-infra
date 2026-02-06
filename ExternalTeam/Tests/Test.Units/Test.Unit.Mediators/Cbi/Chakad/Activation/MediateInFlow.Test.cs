using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.Activation.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Chakad.Activation.Shared;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.Activation
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.Activation.Mediator>
    {
        #region InvalidTheories
        [Theory, MemberData(nameof(ActivationTicketId.InvalidTheories), MemberType = typeof(ActivationTicketId))]
        public async Task MediateInFlow_GenerateInvalidActivationTicketId_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(Customer.InvalidTheories), MemberType = typeof(Customer))]
        public async Task MediateInFlow_GenerateNullCustomer_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(Sign.InvalidTheories), MemberType = typeof(Sign))]
        public async Task MediateInFlow_GenerateNullSign_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(OrganizationInput.InvalidTheories), MemberType = typeof(OrganizationInput))]
        public async Task MediateInFlow_GenerateNullOrganization_ThrowsException(InputTest inputTest) => await Execute(inputTest);


        [Theory, MemberData(nameof(BankCode.InvalidTheories), MemberType = typeof(BankCode))]
        public async Task MediateInFlow_GenerateInvalidBankCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(RequestChallengeCode.InvalidTheories), MemberType = typeof(RequestChallengeCode))]
        public async Task MediateInFlow_GenerateInvalidChallengeCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(CustomerIdCode.InvalidTheories), MemberType = typeof(CustomerIdCode))]
        public async Task MediateInFlow_GenerateInvalidCustomerIdCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(CustomerIdType.InvalidTheories), MemberType = typeof(CustomerIdType))]
        public async Task MediateInFlow_GenerateInvalidCustomerIdType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(OrganizationIdCode.InvalidTheories), MemberType = typeof(CustomerShahabId))]
        public async Task MediateInFlow_GenerateInvalidCustomerShahabId_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(OrganizationIdCode.InvalidTheories), MemberType = typeof(OrganizationIdCode))]
        public async Task MediateInFlow_GenerateInvalidOrganizationIdCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(OrganizationIdType.InvalidTheories), MemberType = typeof(OrganizationIdType))]
        public async Task MediateInFlow_GenerateInvalidOrganizationIdType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(OrganizationShahabId.InvalidTheories), MemberType = typeof(OrganizationShahabId))]
        public async Task MediateInFlow_GenerateInvalidOrganizationShahabId_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(LegalStamp.InvalidTheories), MemberType = typeof(LegalStamp))]
        public async Task MediateInFlow_GenerateInvalidLegalStamp_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(MobileNumber.InvalidTheories), MemberType = typeof(MobileNumber))]
        public async Task MediateInFlow_GenerateInvalidMobileNumber_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(RequestDateTime.InvalidTheories), MemberType = typeof(RequestDateTime))]
        public async Task MediateInFlow_GenerateInvalidRequestDateTime_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(RequestType.InvalidTheories), MemberType = typeof(RequestType))]
        public async Task MediateInFlow_GenerateInvalidRequestType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(SignDate.InvalidTheories), MemberType = typeof(SignDate))]
        public async Task MediateInFlow_GenerateInvalidSignDate_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(SignLegalStamp.InvalidTheories), MemberType = typeof(SignLegalStamp))]
        public async Task MediateInFlow_GenerateInvalidSignLegalStamp_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(SignSignerShahabId.InvalidTheories), MemberType = typeof(SignSignerShahabId))]
        public async Task MediateInFlow_GenerateInvalidSignSignerShahabId_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(SignSignerOrganizationShahabId.InvalidTheories), MemberType = typeof(SignSignerOrganizationShahabId))]
        public async Task MediateInFlow_GenerateInvalidSignSignerOrganizationShahabId_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(SignTokenType.InvalidTheories), MemberType = typeof(SignTokenType))]
        public async Task MediateInFlow_GenerateInvalidSignTokenType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(SimlessIdentifier.InvalidTheories), MemberType = typeof(SimlessIdentifier))]
        public async Task MediateInFlow_GenerateInvalidSimlessIdentifier_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(TokenType.InvalidTheories), MemberType = typeof(TokenType))]
        public async Task MediateInFlow_GenerateInvalidTokenType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        #endregion

        #region PrivateMethods
        private async Task Execute(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(ActivationTestConst.ApplicationJson, DispatcherMessage.ContentType);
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
        #endregion
    }
}
