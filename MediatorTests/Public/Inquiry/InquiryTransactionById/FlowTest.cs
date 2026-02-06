using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Inquiry.InquiryTransactionById
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.Inquiry.TransactionById.Mediator>
    {
        [Theory]
        [InlineData("")]
        [InlineData("C5163-E686a7b835c504bf6bae5521ba7ac3e03-262")]
        public async Task Mediator_InvalidData(string TransactionId)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                                        ""TransactionId"": ""{TransactionId}""
                                                                    }}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }


        [Fact]
        public async Task Mediator_ValidTransactionId_NoRecordFound()
        {
            DispatcherMessage.EndPointResponse = Array.Empty<object>().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1122", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidTransactionId_ChargeTopupPayment()
        {
            DispatcherMessage.EndPointResponse = "[{\"Cardnumber\":\"5022-29**-****-1234\",\"IsSuccess\":true,\"SeqNumber\":\"8234\",\"ReferenceNumber\":\"147852369357951\",\"TransDate\":\"2021/08/14 12:26:12\",\"UnqReferenceNumber\":\"147852369357951\",\"Terminal\":\"ESB\",\"ChargeCompany\":9937,\"CardAmount\":10000,\"Mobile\":\"09123453609\",\"TransactionType\":\"ChargeTopupPayment\"}]";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("TransactionType : ChargeTopupPayment", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidTransactionId_BillPayment()
        {
            DispatcherMessage.EndPointResponse = "[{\"Cardnumber\":\"5022-29**-****-1234\",\"IsSuccess\":false,\"SeqNumber\":\"0\",\"ReferenceNumber\":\"0\",\"TransDate\":null,\"BillIdentification\":\"1234\",\"PaymentIdentification\":\"12345679\",\"Terminal\":\"ESB\",\"TransactionType\":\"BillPayment\"}]";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("TransactionType : BillPayment", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidTransactionId_ThirdPartyPayment()
        {
            DispatcherMessage.EndPointResponse = "[{\"Cardnumber\":\"5022-29**-****-1264\",\"IsSuccess\":true,\"SeqNumber\":\"1431\",\"ReferenceNumber\":\"488327674037\",\"TransDate\":\"2021/08/23 11:07:00\",\"Amount\":10000.00,\"Terminal\":\"ESB\",\"CompanyName\":\"کهریزک\",\"TransactionType\":\"ThirdPartyPayment\"}]";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("TransactionType : ThirdPartyPayment", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
