using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.InsertCreditTransactionRequest
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.InsertCreditTransactionRequest.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
        }
        //Needs valid data
        [Fact]
        public async Task Mediator_SuccessFull()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':2700,
                                                          'TrxRequestIfxType':1,
                                                          'TerminalType':0,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15',
                                                          'IsReverse':'true'
                                                         }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>
                                                        <rsCode>Success</rsCode>
                                                        <inputData>General</inputData>
                                                        <message>عمليات با موفقيت انجام شد</message>
                                                        <coreRSCode></coreRSCode>
                                                        <transactionSequenceCounter>6</transactionSequenceCounter>
                                                   </com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_CardPANEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'',
                                                          'Amount':2700,
                                                          'TrxRequestIfxType':1,
                                                          'TerminalType':0,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15'
                                                      }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_AmountEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':,
                                                          'TrxRequestIfxType':1,
                                                          'TerminalType':0,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15'
                                                      }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_TrxRequestIfxTypeEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':2700,
                                                          'TrxRequestIfxType':,
                                                          'TerminalType':0,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15'
                                                      }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_TerminalTypeEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':2700,
                                                          'TrxRequestIfxType':1,
                                                          'TerminalType':,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15'
                                                      }");


            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_TerminalIdEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':2700,
                                                          'TrxRequestIfxType':1,
                                                          'TerminalType':0,
                                                          'TerminalId':'',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15'
                                                      }");


            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_BankIdEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':2700,
                                                          'TrxRequestIfxType':1,
                                                          'TerminalType':0,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15'
                                                      }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_TransactionDateEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':2700,
                                                          'TrxRequestIfxType':1,
                                                          'TerminalType':0,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'',
                                                          'TransactionTime':'16:00:15'
                                                      }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_TransactionTime_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'502229600000554',
                                                          'Amount':2700,
                                                          'TrxRequestIfxType':1,
                                                          'TerminalType':0,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':''
                                                      }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task InvalidCardPAN_1675()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296010005543',
                                                          'Amount':2700,
                                                          'TrxRequestIfxType':1,
                                                          'TerminalType':0,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15',
                                                          'IsReverse':'true'
                                                         }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>
                                                        <rsCode>InvalidInputData</rsCode>
                                                        <inputData>CardPAN</inputData>
                                                        <message>شماره کارت نامعتبر است</message>
                                                   </com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1675", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task InvalidAmount_1685()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':0,
                                                          'TrxRequestIfxType':1,
                                                          'TerminalType':0,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15',
                                                          'IsReverse':'true'
                                                         }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>
                                                        <rsCode>InvalidInputData</rsCode>
                                                        <inputData>Amount</inputData>
                                                        <message>مبلغ وارد شده نامعتبر است</message>
                                                   </com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1685", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task InvalidTrxRequestIfxType_2114()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':11,
                                                          'TrxRequestIfxType':11,
                                                          'TerminalType':0,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15',
                                                          'IsReverse':'true'
                                                         }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>
                                                        <rsCode>InvalidInputData</rsCode>
                                                        <inputData>IfxType</inputData>
                                                        <message>نوع تراکنش نامعتبر است</message>
                                                   </com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2114", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task InvalidTerminalType_2113()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':11,
                                                          'TrxRequestIfxType':11,
                                                          'TerminalType':8,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15',
                                                          'IsReverse':'true'
                                                         }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>
                                                        <rsCode>InvalidInputData</rsCode>
                                                        <inputData>TerminalType</inputData>
                                                        <message>نوع پایانه نامعتبر است</message>
                                                   </com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2113", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task InvalidTerminalId_2112()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':11,
                                                          'TrxRequestIfxType':11,
                                                          'TerminalType':8,
                                                          'TerminalId':'98059',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15',
                                                          'IsReverse':'true'
                                                         }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>
                                                        <rsCode>InvalidInputData</rsCode>
                                                        <inputData>TerminalId</inputData>
                                                        <message>شناسه پایانه نامعتبر است</message>
                                                   </com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2112", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task InvalidBankId_2116()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':11,
                                                          'TrxRequestIfxType':11,
                                                          'TerminalType':8,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'33',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15',
                                                          'IsReverse':'true'
                                                         }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>
                                                        <rsCode>InvalidInputData</rsCode>
                                                        <inputData>BankId</inputData>
                                                        <message>بانک پذیرنده نامعتبر است</message>
                                                   </com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2116", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task InvalidTransactionDate_1984()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':11,
                                                          'TrxRequestIfxType':11,
                                                          'TerminalType':8,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1199/09/10',
                                                          'TransactionTime':'16:00:15',
                                                          'IsReverse':'true'
                                                         }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>
                                                        <rsCode>InvalidInputData</rsCode>
                                                        <inputData>TransactionDate</inputData>
                                                        <message>تاریخ تراکنش نامعتبر است</message>
                                                   </com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1984", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task InvalidTransactionTime_2118()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':11,
                                                          'TrxRequestIfxType':11,
                                                          'TerminalType':8,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'87:00:15',
                                                          'IsReverse':'true'
                                                         }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>
                                                        <rsCode>InvalidInputData</rsCode>
                                                        <inputData>TransactionTime</inputData>
                                                        <message>زمان تراکنش نامعتبر است</message>
                                                   </com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2118", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task RepititiveRequest_2119()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'CardPAN':'5022296000005543',
                                                          'Amount':11,
                                                          'TrxRequestIfxType':11,
                                                          'TerminalType':8,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15',
                                                          'IsReverse':'true'
                                                         }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>
                                                        <rsCode>RequestIsDone</rsCode>
                                                        <inputData>General</inputData>
                                                        <message>عملیات درخواستی قبلا انجام شده است</message>
                                                   </com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2119", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task DestCardForInvalidTransactionType_2115()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                     'CardPAN':'5022296000005543',
                                                          'Amount':11,
                                                          'TrxRequestIfxType':11,
                                                          'TerminalType':8,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15',
                                                          'IsReverse':'true',
                                                          'DestCardPAN':'5022296000005542'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>
                                                        <rsCode>InvalidInputData</rsCode>
                                                        <inputData>DestinationIdentifier</inputData>
                                                        <message>شماره کارت مقصد نباید وارد شود</message>
                                                   </com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2115", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task SameDestCardForValidTransactionType_2115()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                     'CardPAN':'5022296000005543',
                                                          'Amount':11,
                                                          'TrxRequestIfxType':11,
                                                          'TerminalType':8,
                                                          'TerminalId':'9805415569',
                                                          'BankId':'610433',
                                                          'TransactionDate':'1399/09/10',
                                                          'TransactionTime':'16:00:15',
                                                          'IsReverse':'true',
                                                          'DestCardPAN':'5022296000005543'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>
                                                        <rsCode>InvalidInputData</rsCode>
                                                        <inputData>DestinationIdentifier</inputData>
                                                        <message>شماره کارت مبدا و مقصد یکسان است</message>
                                                   </com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :2115", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
