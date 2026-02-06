using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Public.HubShaparak.TransactionInquirySyncInitOrder.Builders.RequestModelBuilder;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Public.HubShaparak.TransactionInquirySyncInitOrder
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Shaparak.TransactionInquirySync.InitOrder.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_GenerateTransactionInquiryValidModelIssuer_SuccessInflow()
        {
            var input = $@"";
            if (string.IsNullOrWhiteSpace(input))
                input = BaseRequestModelBuilder.TransactionInquiryValidModelIssuer.ToJson();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            DispatcherMessage.MediadtorEndPoints = new List<string>()
            {
               string.Empty, "Hub/TransactionInquiryIssuer","Hub/TransactionInquiryAcquirer", string.Empty
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(1, DispatcherMessage.MediatorIndex);
        }

        [Fact]
        public async Task MediateInFlow_GenerateTransactionInquiryValidModelAcquirer_SuccessInflow()
        {
            var input = $@"";
            if (string.IsNullOrWhiteSpace(input))
                input = BaseRequestModelBuilder.TransactionInquiryValidModelAcquirer.ToJson();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            DispatcherMessage.MediadtorEndPoints = new List<string>()
            {
               string.Empty, "Hub/TransactionInquiryIssuer","Hub/TransactionInquiryAcquirer", string.Empty
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(2, DispatcherMessage.MediatorIndex);
        }
    }
}
