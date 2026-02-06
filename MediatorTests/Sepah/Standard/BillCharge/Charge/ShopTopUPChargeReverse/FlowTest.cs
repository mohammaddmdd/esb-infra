using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Standard.BillCharge.Charge.ShopTopUPChargeReverse
{
    public class FlowTest : MediatorInitializer<Mediator.Charging.ShopTopUPChargeReverse.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.Client.CIFNickname = "testtt";
        }
        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""TransactionId"":""C5163-E099fd51a178a41f29ef6557db48f45d2-20210422125532520-3408"",""TraceNo"":""569823"",""ReferenceNo"":""199883495712""}"},
            new object[] {@"{""TransactionId"":""C5163-E099fd51a178a41f29ef6557db48f45d2-20210422125532520-3408"",""ClientGuid"":""139901012050453334445555555555"",""ReferenceNo"":""199883495712""}"},
            new object[] {@"{""TransactionId"":""C5163-E099fd51a178a41f29ef6557db48f45d2-20210422125532520-3408"",""ClientGuid"":""139901012050453334445555555555"",""TraceNo"":""569823""}"},
            new object[] {@"{""ClientGuid"":""139901012050453334445555555555"",""TraceNo"":""569823"",""ReferenceNo"":""199883495712""}"},
        };
        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_WithInvalidData_ThrowException(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E099fd51a178a41f29ef6557db48f45d2-20210422125532520-3408"",""ClientGuid"":""139901012050453334445555555555"",""TraceNo"":""569823"",""ReferenceNo"":""199883495712""}");
            DispatcherMessage.SetExtraValue("BillChargeToken", "Test");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                                                        ""Guid"":""esbfn92021011212073334445555555555"",
                                                        ""RsCode"":00,
                                                        ""Error"":null,
                                                        ""EChargeId"":""895623458667"",
                                                        ""ReceivedDt"":""2021‐04‐13 16:23:01"",
                                                        ""ReferenceNo"":""895623458667"",
                                                        ""TraceNo"":""23458""
                                                    }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithInValidData_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E099fd51a178a41f29ef6557db48f45d2-20210422125532520-3408"",""ClientGuid"":""139901012050453334445555555555"",""TraceNo"":""569823"",""ReferenceNo"":""199883495712""}");
            DispatcherMessage.SetExtraValue("BillChargeToken", "Test");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                                                        ""Guid"":""esbfn92021011212073334445555555555"",
                                                        ""RsCode"":1,
                                                        ""Error"":""ناموفق""
                                                    }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithInValidDataAndForbiddenMessageInResult_ChangeMediatorIndexIntoZero()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E099fd51a178a41f29ef6557db48f45d2-20210422125532520-3408"",""ClientGuid"":""139901012050453334445555555555"",""TraceNo"":""569823"",""ReferenceNo"":""199883495712""}");
            DispatcherMessage.SetExtraValue("BillChargeToken", "Test");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(DispatcherMessage.MediatorIndex, 0);
        }
        [Fact]
        public async Task Mediator_WithInValidDataAndBillChargeMessage_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""TransactionId"":""C5163-E099fd51a178a41f29ef6557db48f45d2-20210422125532520-3408"",""ClientGuid"":""139901012050453334445555555555"",""TraceNo"":""569823"",""ReferenceNo"":""199883495712""}");
            DispatcherMessage.SetExtraValue("BillChargeToken", "Test");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                                                        ""Guid"":""esbfn92021011212073334445555555555"",
                                                        ""RsCode"":2,
                                                        ""Error"":""ناموفق""
                                                    }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithoutToken_ChangeMediatorIndexIntoZero()
        {
            DispatcherMessage.MediatorNamespaces.Add("Mediator.BillCharge.GetToken");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                ""TransactionId"":""C5163-E099fd51a178a41f29ef6557db48f45d2-20210422125532520-3408"",""ClientGuid"":""139901012050453334445555555555"",""TraceNo"":""569823"",""ReferenceNo"":""199883495712""
                                                                   }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(DispatcherMessage.MediatorIndex, 0);
        }

    }
}