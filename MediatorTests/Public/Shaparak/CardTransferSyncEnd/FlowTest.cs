using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Shaparak.CardTransferSyncEnd
{
    public class FlowTest : MediatorInitializer<Mediator.Shaparak.CardTransferSyncEnd.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidRequest()
        {
            var req = @"{
                        ""RsCode"":1,
                        ""Message"":""The operation finished successfuly."",
                        ""RefNumber"":1213848,
                        ""TransDate"":""2020/11/12 15:35:36"",
                        ""SeqNumber"":1148,
                        ""IsSuccess"":true
                        }";

            long amount = 10000;

            DispatcherMessage.SetExtraValue("TransactionResponse", req);
            DispatcherMessage.SetExtraValue("IssuerAmount", amount);
            DispatcherMessage.SetExtraValue("IssuerTransactionId", "C5163-E4e0cc06ad1844b9180358a9084f48aab-2530");
            DispatcherMessage.RequestResponse=new RequestResponseModel{RequestDateTime = DateTime.Now};
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.Transactions.Add(new Transaction<TransferCardTransaction>("", 0, new TransferCardTransaction(), TransactionKind.PayOrder));
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_NotValidRequestNullIpgResponse()
        {
            var req = @"";

            DispatcherMessage.SetExtraValue("TransactionResponse", req);
            DispatcherMessage.SetExtraValue("IssuerAmount", 10000);
            DispatcherMessage.SetExtraValue("IssuerTransactionId", "1000-C7dea31b314f64f1d94a9469d1a57b636-683");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_NotValidRequest()
        {
            var req = @"{""test"":false}";

            DispatcherMessage.SetExtraValue("TransactionResponse", req);
            DispatcherMessage.SetExtraValue("IssuerAmount", 10000);
            DispatcherMessage.SetExtraValue("IssuerTransactionId", "1000-C7dea31b314f64f1d94a9469d1a57b636-683");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.Transactions.Add(new Transaction<TransferCardTransaction>("", 0, new TransferCardTransaction(), TransactionKind.PayOrder));
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_IpgFailedResponse()
        {
            var req = @"{
                    ""RsCode"":0,
                    ""IsSuccess"":false
                    }";

            DispatcherMessage.SetExtraValue("TransactionResponse", req);
            DispatcherMessage.SetExtraValue("IssuerAmount", 10000);
            DispatcherMessage.SetExtraValue("IssuerTransactionId", "1000-C7dea31b314f64f1d94a9469d1a57b636-683");

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = @"{
                                                    ""RsCode"": 0,
                                                    ""IsSuccess"": false,                                                    
                                                }";
            DispatcherMessage.Transactions.Add(new Transaction<TransferCardTransaction>("", 0, new TransferCardTransaction(), TransactionKind.PayOrder));
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
