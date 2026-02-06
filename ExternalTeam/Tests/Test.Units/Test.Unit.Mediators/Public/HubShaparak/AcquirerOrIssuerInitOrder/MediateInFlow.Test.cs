using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Public.HubShaparak.AcquirerOrIssuerInitOrder.Builders.RequestModelBuilder;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Public.HubShaparak.AcquirerOrIssuerInitOrder
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Shaparak.AcquirerOrIssuer.InitOrder.Mediator>
    {
        public MediateInFlowTest()
        {
            DispatcherMessage.ApiOptions.Add("EdqamBins", "");
            DispatcherMessage.ApiOptions.Add("FirstBin", "502229");
            DispatcherMessage.ApiOptions.Add("SecondBin", "502229");
        }

        [Fact]
        public async Task MediateInFlow_GenerateInvalidModel_ThrowsException()
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.InvalidModel.ToJson());
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateCardTransferValidModelFirstBinIssuer_SuccessInflow()
        {
            var input = $@"";
            if (string.IsNullOrWhiteSpace(input))
                input = BaseRequestModelBuilder.CardTransferValidModelFirstBinIssuer.ToJson();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            DispatcherMessage.MediadtorEndPoints = new List<string>()
            {
               string.Empty, "Hub/CardTransferAcquirer","Hub/CardTransferAutoVerify","Hub/CardTransferIssuer", string.Empty
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(3, DispatcherMessage.MediatorIndex);
        }

        [Fact]
        public async Task MediateInFlow_GenerateCardTransferValidModelSecondBinIssuer_SuccessInflow()
        {
            var input = $@"";
            if (string.IsNullOrWhiteSpace(input))
                input = BaseRequestModelBuilder.CardTransferValidModelSecondBinIssuer.ToJson();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            DispatcherMessage.MediadtorEndPoints = new List<string>()
            {
               string.Empty, "Hub/CardTransferAcquirer","Hub/CardTransferAutoVerify","Hub/CardTransferIssuer", string.Empty
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(3, DispatcherMessage.MediatorIndex);
        }

        [Fact]
        public async Task MediateInFlow_GenerateCardTransferValidModelAutoVerify_SuccessInflow()
        {
            var input = $@"";
            if (string.IsNullOrWhiteSpace(input))
                input = BaseRequestModelBuilder.CardTransferValidModelAutoVerify.ToJson();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            DispatcherMessage.MediadtorEndPoints = new List<string>()
            {
               string.Empty, "Hub/CardTransferAcquirer","Hub/CardTransferAutoVerify","Hub/CardTransferIssuer", string.Empty
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(2, DispatcherMessage.MediatorIndex);
        }

        [Fact]
        public async Task MediateInFlow_GenerateCardTransferValidModelAcquirer_SuccessInflow()
        {
            var input = $@"";
            if (string.IsNullOrWhiteSpace(input))
                input = BaseRequestModelBuilder.CardTransferValidModelAcquirer.ToJson();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            DispatcherMessage.MediadtorEndPoints = new List<string>()
            {
               string.Empty, "Hub/CardTransferAcquirer","Hub/CardTransferAutoVerify","Hub/CardTransferIssuer", string.Empty
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(1, DispatcherMessage.MediatorIndex);
        }

        [Fact]
        public async Task MediateInFlow_GenerateCardHolderValidModelIssuer_SuccessInflow()
        {
            var input = $@"";
            if (string.IsNullOrWhiteSpace(input))
                input = BaseRequestModelBuilder.CardHolderValidModelIssuer.ToJson();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            DispatcherMessage.MediadtorEndPoints = new List<string>()
            {
               string.Empty, "Hub/CardHolderInquiryIssuer","Hub/CardHolderInquiryAcquirer", string.Empty
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(1, DispatcherMessage.MediatorIndex);
        }

        [Fact]
        public async Task MediateInFlow_GenerateCardHolderValidModelAcquirer_SuccessInflow()
        {
            var input = $@"";
            if (string.IsNullOrWhiteSpace(input))
                input = BaseRequestModelBuilder.CardHolderValidModelAcquirer.ToJson();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            DispatcherMessage.MediadtorEndPoints = new List<string>()
            {
               string.Empty, "Hub/CardHolderInquiryIssuer","Hub/CardHolderInquiryAcquirer", string.Empty
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(2, DispatcherMessage.MediatorIndex);
        }
    }
}
