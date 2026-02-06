using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Pod.PodDgt.GetShebaInfoCbi.PodIbanInquiryOrder.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Pod.PodDgt.GetShebaInfoCbi.PodIbanInquiryOrder
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Cbi.PodIbanInquiry.Order.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.MediatorNamespaces = new System.Collections.Generic.List<string>()
            {
                "Mediator.Ex.Cbi.PodIbanInquiry.Order",
                "Mediator.Dgt.PodDgt.GetShebaInfo",
                "Mediator.Ex.Cbi.PodIbanInquiry.Result",
                "Mediator.Ex.Cbi.AcquirerInquiryIban"
            };
        }

        [Theory]
        [MemberData(nameof(Iban.InvalidModel), MemberType = typeof(Iban))]
        public async Task MediateInFlow_GenerateInvalidIban_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(ApplicantBicCode.InvalidModel), MemberType = typeof(ApplicantBicCode))]
        public async Task MediateInFlow_GenerateInvalidApplicantBicCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessNotPodModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateNotPodValidIban_SuccessInflow(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add("PodIbanPattern", "05700777");

            var input = @"";
            input = string.IsNullOrWhiteSpace(input) ? inputTest.RequestBody : input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(3, DispatcherMessage.MediatorIndex);
            Assert.True(DispatcherMessage.IsPreMediationStep);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessPodModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GeneratePodValidIban_SuccessInflow(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add("PodIbanPattern", "05700777");

            var input = @"";
            input = string.IsNullOrWhiteSpace(input) ? inputTest.RequestBody : input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.DGT.PODDGT.GETSHEBAINFO"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("OriginalKey"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
        }
    }
}
