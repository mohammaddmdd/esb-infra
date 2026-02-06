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

namespace MediatorTests.Public.Core.InquiraySatnawithTransactionId
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.InquiraySatnawithTransactionId.Mediator>
    {
        List<string> Mediators = new List<string>
        {
                "Mediator.Core.InquiraySatnawithTransactionId",
                "Mediator.Core.GetTransactionCodeFromTransactionId",
                "Mediator.Core.GetSatnaReferenceNumberByTransactionCode",
                "Mediator.Core.GetSatnaTransferList"
        };

        [Fact]
        public async Task Mediator_UserReferenceNumber_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionId': '', 'TransactionCode': '', 'UserReferenceNumber': '139907140571000001', 'CustomerNumber':'10017'}");
            DispatcherMessage.MediatorNamespaces = Mediators;
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var payaInquiryModel = DispatcherMessage.GetExtraValue<string>("SatnaInquiryRequest");
            JProperty property = JObject.Parse(payaInquiryModel).Properties().SingleOrDefault(x => x.Name == "TransactionNumber");
            string transactionNumber = string.Empty;
            if (property != null)
                transactionNumber = property.Value.ToString();

            var CheckResult =
                    DispatcherMessage.MediatorIndex == DispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetSatnaTransferList")
                    &&
                    transactionNumber == "139907140571000001";
 
            Assert.True(CheckResult);
        }

        [Fact]
        public async Task Mediator_TransactionCode_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionId': '', 'TransactionCode': '0.0.0.0:8080$45_1601903816490_admin_10.20.11.112_100', 'UserReferenceNumber': '', 'CustomerNumber':'10017'}");
            DispatcherMessage.MediatorNamespaces = Mediators;
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var transactionCode = DispatcherMessage.GetExtraValue<string>("CoreTransactionCode");

            var CheckResult =
                    DispatcherMessage.MediatorIndex == DispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetSatnaReferenceNumberByTransactionCode")
                    &&
                    transactionCode == "0.0.0.0:8080$45_1601903816490_admin_10.20.11.112_100";

            Assert.True(CheckResult);
        }

        [Fact]
        public async Task Mediator_TransactionId_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionId': 'C5163-Eb91cc77632d04b7095cc12952a8d80b2-20201005164525427-3345', 'TransactionCode': '', 'UserReferenceNumber': '', 'CustomerNumber':'10017'}");
            DispatcherMessage.MediatorNamespaces = Mediators;
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var TransactionId = DispatcherMessage.GetExtraValue<string>("TransactionId");

            var CheckResult =
                    DispatcherMessage.MediatorIndex == DispatcherMessage.MediatorNamespaces.IndexOf("Mediator.Core.GetTransactionCodeFromTransactionId")
                    &&
                    TransactionId == "C5163-Eb91cc77632d04b7095cc12952a8d80b2-20201005164525427-3345";

            Assert.True(CheckResult);
        }


        [Fact]
        public async Task Mediator__IfNullOrEmpty1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionId': '', 'TransactionCode': '', 'UserReferenceNumber': '', 'CustomerNumber':'10017'}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }



    }
}
