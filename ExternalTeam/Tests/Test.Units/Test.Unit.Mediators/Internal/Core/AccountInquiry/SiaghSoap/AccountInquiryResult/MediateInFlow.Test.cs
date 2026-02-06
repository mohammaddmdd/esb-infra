using Xunit;
using System;
using System.IO;
using System.Text;
using System.Xml.Linq;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Mediator.Ex.Ahkam.AccountInquiry.Result.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Ahkam.AccountInquiry.Result.Models;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryResult.Models;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryResult.Helper;
using Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryResult.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryResult
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Ahkam.AccountInquiry.Result.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
            {
                inputRequest = inputTest.RequestBody;
            }
            DispatcherMessage.SetExtraValue($"{AccountInquiryEndConsts.Response}-{AccountInquiryEndConsts.InternalAccountInquiryName}", inputRequest);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endpoint = DispatcherMessage.EndPointResponse;
            var inputElements = XElement.Load(new MemoryStream(Encoding.UTF8.GetBytes(endpoint)));
            var decryptedData = CommonHelper.DecryptedData(inputElements.Value);
            var actualData = decryptedData.JsonDeserialize<InternalResponse>();
            var expected = inputRequest.JsonDeserialize<InternalResponseTest>();
            Assert.NotEmpty(endpoint);
            Assert.Contains("SignedOutput", endpoint);
            Assert.Equal(AccountInquiryEndConsts.XmlContentType, DispatcherMessage.ContentType);
            actualData.Should().BeEquivalentTo(expected);
        }
        [Fact]
        public async Task MediateInFlow_GenerateInvalidModel_UnSuccessInflow()
        {
            try
            {
                DispatcherMessage.SetExtraValue($"{AccountInquiryEndConsts.Response}-{AccountInquiryEndConsts.InternalAccountInquiryName}", string.Empty);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var resultMessage = await RequestManager.GetThirdPartyResultMessages("Siagh", ((MediatorException)ex).RsCode.ToString());
                Assert.Equal("به علت بروز مشکل عملیات شما انجام نشد", resultMessage.FaMessage);
            }
        }
    }
}
