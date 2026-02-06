using System;
using System.Collections.Generic;
using System.Text;
using UnitTest.Infrastructure;
using Mediator.Core.GetBailInfo;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Newtonsoft.Json.Linq;
using System.Linq;

namespace MediatorTests.Public.Core.InquirayPayawithTransactionId
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.InquirayPayawithTransactionId.Mediator>
    {
        List<string> Mediators = new List<string>
        {
                "Mediator.Core.InquirayPayawithTransactionId",
                "Mediator.Core.GetTransactionCodeFromTransactionId",
                "Mediator.Core.GetPayaEndToEndIdByTransactionCode",
                "Mediator.Core.GetPayaTransferList"
        };

        [Fact]
        public async Task Mediator_EndToEnd_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionId': '', 'TransactionCode': '', 'EndToEndId': '9812280572575206'}");
            DispatcherMessage.MediatorNamespaces = Mediators;
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var payaInquiryModel = DispatcherMessage.GetExtraValue<string>("PayaInquiryRequest");
            JProperty property = JObject.Parse(payaInquiryModel).Properties().SingleOrDefault(x => x.Name == "TransactionNumber");
            string transactionNumber = string.Empty;
            if (property != null)
                transactionNumber = property.Value.ToString();

            var CheckResult =
                    DispatcherMessage.MediatorIndex == DispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetPayaTransferList")
                    &&
                    transactionNumber == "9812280572575206";
 
            Assert.True(CheckResult);
        }

        [Fact]
        public async Task Mediator_TransactionCode_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionId': '', 'TransactionCode': '0.0.0.0:8080$98_1584537152023_admin_10.20.11.112_100', 'EndToEndId': ''}");
            DispatcherMessage.MediatorNamespaces = Mediators;
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var transactionCode = DispatcherMessage.GetExtraValue<string>("CoreTransactionCode");

            var CheckResult =
                    DispatcherMessage.MediatorIndex == DispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetPayaEndToEndIdByTransactionCode")
                    &&
                    transactionCode == "0.0.0.0:8080$98_1584537152023_admin_10.20.11.112_100";

            Assert.True(CheckResult);
        }

        [Fact]
        public async Task Mediator_TransactionId_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionId': 'C3109-E4cbf30f908dc4b92a92f71cca0e02bbe-2759', 'TransactionCode': '', 'EndToEndId': ''}");
            DispatcherMessage.MediatorNamespaces = Mediators;
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var TransactionId = DispatcherMessage.GetExtraValue<string>("TransactionId");

            var CheckResult =
                    DispatcherMessage.MediatorIndex == DispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetTransactionCodeFromTransactionId")
                    &&
                    TransactionId == "C3109-E4cbf30f908dc4b92a92f71cca0e02bbe-2759";

            Assert.True(CheckResult);
        }


        [Fact]
        public async Task Mediator__IfNullOrEmpty1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'TransactionId': '', 'TransactionCode': '', 'EndToEndId': ''}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }



    }
}
