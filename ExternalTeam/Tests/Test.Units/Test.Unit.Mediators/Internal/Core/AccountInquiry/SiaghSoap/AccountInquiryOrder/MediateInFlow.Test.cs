using Xunit;
using System;
using System.Text;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Mediator.Ex.Ahkam.AccountInquiry.Order.Shared;
using Mediator.Ex.Ahkam.AccountInquiry.Order.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryOrder.Helper;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryOrder.Models;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryOrder.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryOrder.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryOrder
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Ahkam.AccountInquiry.Order.Mediator>
    {
        [Theory]
        [MemberData(nameof(Organization.InvalidModel), MemberType = typeof(Organization))]
        public async Task MediateInFlow_GenerateInvalidOrganization_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.StaticValues.Add(AccountInquiryConsts.AhkamOrganizations, "1,2,3");
                var encryptedData = CommonHelper.EncryptedData(inputTest.RequestBody);
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($"<SignedInput>{encryptedData}</SignedInput>");
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var resultMessage = await RequestManager.GetThirdPartyResultMessages("Siagh", ((MediatorException)ex).RsCode.ToString());
                Assert.Equal("مرجع درخواست کننده معتبر نمیباشد.", resultMessage.FaMessage);
            }
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            DispatcherMessage.StaticValues.Add(AccountInquiryConsts.AhkamOrganizations, "1,2,3");
            var encryptedData = CommonHelper.EncryptedData(inputRequest);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($"<SignedInput>{encryptedData}</SignedInput>");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var internalActual = DispatcherMessage.GetExtraValue<string>($"{AccountInquiryConsts.Request}-{AccountInquiryConsts.InternalMediatorName}");
            var actual = internalActual.JsonDeserialize<OutputRequest>();
            var inputReq = inputTest.RequestBody.JsonDeserialize<InputRequestModel>();
            var expectedValue = InternalInputRequest.Create(inputReq);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>($"{AccountInquiryConsts.Request}-{AccountInquiryConsts.InternalMediatorName}"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>($"{AccountInquiryConsts.Request}-{AccountInquiryConsts.InternalEndMediatorName}"));
            Assert.NotEmpty(internalActual);
            actual.Should().BeEquivalentTo(expectedValue);
        }
    }
}
