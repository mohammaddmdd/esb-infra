using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Sepah.Standard.Switch
{
    public class FlowTest : MediatorInitializer<Mediator.Switch.PaymentReport.Mediator>
    {
        public Mediator.Switch.Login.Mediator LoginMediator =>
          (Mediator.Switch.Login.Mediator)Activator.CreateInstance(typeof(Mediator.Switch.Login.Mediator));

        [Fact]
        public async Task Mediator_SuccessFull_PinCharge()
        {
            DispatcherMessage.SetExtraValue("SwitchToken", "SwitchTokenValue");
            DispatcherMessage.SetExtraValue("XSRF-TOKEN", "XSRF-TOKEN Value");
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                    'CardNumber': '6276481000000089',
                    'Type': '1002',
                    'DateFrom': '13991209',
                    'DateTo': '13991209',
                    'TimeFrom': '092901',
                    'TimeTo': '093500'
                        }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{ 
                                                    ""responseCode"":""100"",
                                                    ""data"":[{ ""transactionDate"":""1399/12/09"",
                                                                ""srcTrnseqcntr"":""4263"",
                                                                ""networkRefId"":""1384799946"",
                                                                ""terminalTypeCode"":""ATM"",
                                                                ""isSuccess"":false,
                                                                ""amount"":20000,
                                                                ""charge"":""null"",
                                                                ""thirdName"":""202175"",
                                                                ""billId"":null,
                                                                ""billPaymentId"":null,
                                                                ""topup"":"""",
                                                                ""cardNumber"":""6276481000000089"",
                                                                ""secoundCardNumber"":null,
                                                                ""transactionTypeId"":119}],
                                                                ""totalCount"":null}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
        [Fact]
        public async Task Mediator_SuccessFull_TopUpPin()
        {
            DispatcherMessage.SetExtraValue("SwitchToken", "SwitchTokenValue");
            DispatcherMessage.SetExtraValue("XSRF-TOKEN", "XSRF-TOKEN Value");
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                    'CardNumber': '6276481000000089',
                    'Type': '1011',
                    'DateFrom': '13991209',
                    'DateTo': '13991209',
                    'TimeFrom': '092901',
                    'TimeTo': '093500'
                        }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{ 
                                                    ""responseCode"":""100"",
                                                    ""data"":[{ ""transactionDate"":""1399/12/09"",
                                                                ""srcTrnseqcntr"":""4263"",
                                                                ""networkRefId"":""1384799946"",
                                                                ""terminalTypeCode"":""ATM"",
                                                                ""isSuccess"":false,
                                                                ""amount"":20000,
                                                                ""charge"":""null"",
                                                                ""thirdName"":""202175"",
                                                                ""billId"":null,
                                                                ""billPaymentId"":null,
                                                                ""topup"":"""",
                                                                ""cardNumber"":""6276481000000089"",
                                                                ""secoundCardNumber"":null,
                                                                ""transactionTypeId"":119},],
                                                                ""totalCount"":null}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_SuccessFull_Bill()
        {
            DispatcherMessage.SetExtraValue("SwitchToken", "SwitchTokenValue");
            DispatcherMessage.SetExtraValue("XSRF-TOKEN", "XSRF-TOKEN Value");
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                    'CardNumber': '6276481000000089',
                    'Type': '1001',
                    'DateFrom': '13991209',
                    'DateTo': '13991209',
                    'TimeFrom': '092901',
                    'TimeTo': '093500'
                        }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{ 
                                                    ""responseCode"":""100"",
                                                    ""data"":[{ ""transactionDate"":""1399/12/09"",
                                                                ""srcTrnseqcntr"":""4263"",
                                                                ""networkRefId"":""1384799946"",
                                                                ""terminalTypeCode"":""ATM"",
                                                                ""isSuccess"":false,
                                                                ""amount"":20000,
                                                                ""charge"":""null"",
                                                                ""thirdName"":""202175"",
                                                                ""billId"":null,
                                                                ""billPaymentId"":null,
                                                                ""topup"":"""",
                                                                ""cardNumber"":""6276481000000089"",
                                                                ""secoundCardNumber"":null,
                                                                ""transactionTypeId"":119}],
                                                                ""totalCount"":null}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_CardNumber_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                    'CardNumber': '',
                    'Type': '1002',
                    'DateFrom': '13990819',
                    'DateTo': '13990824',
                    'TimeFrom': '',
                    'TimeTo': ''
                        }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_Type_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                    'CardNumber': '5022291059290900',
                    'Type': '',
                    'DateFrom': '13990819',
                    'DateTo': '13990824',
                    'TimeFrom': '',
                    'TimeTo': ''
                        }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_DateFrom_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                    'CardNumber': '5022291059290900',
                    'Type': '1002',
                    'DateFrom': '',
                    'DateTo': '13990824',
                    'TimeFrom': '',
                    'TimeTo': ''
                        }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_InvalidTransactionType()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                    'CardNumber': '5022291059290900',
                    'Type': '1020',
                    'DateFrom': '13990819',
                    'DateTo': '13990824',
                    'TimeFrom': '',
                    'TimeTo': ''
                        }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                            'ResponseCode': '500',
                                            'Data': null,                                          
                                                }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1016", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidCardNumberLength_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                    'CardNumber': '50222910592909',
                    'Type': '1002',
                    'DateFrom': '',
                    'DateTo': '13990824',
                    'TimeFrom': '',
                    'TimeTo': ''
                        }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
    }
}
