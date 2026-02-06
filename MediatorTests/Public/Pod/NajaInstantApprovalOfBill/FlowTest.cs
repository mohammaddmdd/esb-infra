using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pod.NajaInstantApprovalOfBill
{
    public class FlowTest : MediatorInitializer<Mediator.Pod.NajaInstantApprovalOfBill.Mediator>
    {
        [Fact]
        public async Task Mediator_SuccessFul()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                            'TransactionId':'C5163-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3499',
	                                                        'BillId':'1',
                                                            'PaymentId':'1',
                                                            'BankBranchCode':'1',
                                                            'PaymentDeviceTypeId':'1',
                                                            'PaymentDate':'1399/12/05 22:20:15',
                                                            'ConsistencyCode':'1',
                                                            'RecievedDate':'1399/12/05 12:20:15',
                                                            'Amount':'1'
                                                      }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
                        {
                            ""hasError"": false,
                            ""messageId"": 0,
                            ""referenceNumber"": ""116480238"",
                            ""errorCode"": 0,
                            ""count"": 0,
                            ""ott"": ""4f87cce0da18b424"",
                            ""result"": {
                                ""result"": ""<soap:Envelope xmlns:soap=\""http://schemas.xmlsoap.org/soap/envelope/\""><soap:Body><ns1:addInfoResponse xmlns:ns1=\""http://core.webservice.bank.banking.rahvar.nrdc.com/\""><return xmlns:ns2=\""http://core.webservice.bank.banking.rahvar.nrdc.com/\"" xmlns:ns3=\""http://webservice.inq.banking.rahvar.nrdc.com/\""><errorCode>0</errorCode><message>insert successfully</message><version>1.2</version></return></ns1:addInfoResponse></soap:Body></soap:Envelope>"",
                                ""header"": {
                                    ""Transfer-Encoding"": ""chunked"",
                                    ""Server"": ""nginx/1.16.1"",
                                    ""Connection"": ""keep-alive"",
                                    ""Date"": ""Sat, 19 Dec 2020 15:02:38 GMT"",
                                    ""Content-Type"": ""text/plain; charset=utf-8""
                                },
                                ""statusCode"": 200
                            }
                        }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_TransactionIdEmpty_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                      'TransactionId':'',
	                                                        'BillId':'1',
                                                            'PaymentId':'1',
                                                            'BankBranchCode':'1',
                                                            'PaymentDeviceTypeId':'1',
                                                            'PaymentDate':'1399/12/05 12:20:15',
                                                            'ConsistencyCode':'1',
                                                            'RecievedDate':'1399/12/05 12:20:15',
                                                            'Amount':'1'
                                                      }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_InvalidDateFormat_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                                                       'TransactionId':'C5163-Eca490c2850fe46b8b0c5d65624aead25-20201007095846429-3499',
	                                                        'BillId':'1',
                                                            'PaymentId':'1',
                                                            'BankBranchCode':'1',
                                                            'PaymentDeviceTypeId':'1',
                                                            'PaymentDate':'1399/12/05 12:20',
                                                            'ConsistencyCode':'1',
                                                            'RecievedDate':'1399/12/05 12:20',
                                                            'Amount':'1'
                                                      }");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_InvalidUsername_815()
        {
            DispatcherMessage.EndPointResponse = @"                        
                    {
                        ""hasError"": false,
                        ""messageId"": 0,
                        ""referenceNumber"": ""116478811"",
                        ""errorCode"": 0,
                        ""count"": 0,
                        ""ott"": ""ebe8071d2d17825a"",
                        ""result"": {
                                    ""result"": ""<soap:Envelope xmlns:soap=\""http://schemas.xmlsoap.org/soap/envelope/\""><soap:Body><ns1:addInfoResponse    xmlns:ns1=\""http://core.webservice.bank.banking.rahvar.nrdc.com/\""><return xmlns:ns2=\""http://core.webservice.bank.banking.rahvar.nrdc.com/\"" xmlns:ns3=\""http://webservice.inq.banking.rahvar.nrdc.com/\""><errorCode>100</errorCode><message>authentication is failed</message><version>1.2</version></return></ns1:addInfoResponse></soap:Body></soap:Envelope>"",
                            ""header"": {
                                        ""Transfer-Encoding"": ""chunked"",
                                ""Server"": ""nginx/1.16.1"",
                                ""Connection"": ""keep-alive"",
                                ""Date"": ""Sat, 19 Dec 2020 14:20:48 GMT"",
                                ""Content-Type"": ""text/plain; charset=utf-8""
                            },
                            ""statusCode"": 200
                        }
                            }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :815", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_NullPaymentId_1063()
        {
            DispatcherMessage.EndPointResponse = @"                        
                    {
                        ""hasError"": false,
                        ""messageId"": 0,
                        ""referenceNumber"": ""116480850"",
                        ""errorCode"": 0,
                        ""count"": 0,
                        ""ott"": ""c13a66b3b0d356cd"",
                        ""result"": {
                                    ""result"": ""<soap:Envelope xmlns:soap=\""http://schemas.xmlsoap.org/soap/envelope/\""><soap:Body><ns1:addInfoResponse xmlns:ns1=\""http://core.webservice.bank.banking.rahvar.nrdc.com/\""><return xmlns:ns2=\""http://core.webservice.bank.banking.rahvar.nrdc.com/\"" xmlns:ns3=\""http://webservice.inq.banking.rahvar.nrdc.com/\""><errorCode>325</errorCode><message>paymentId is null</message><version>1.2</version></return></ns1:addInfoResponse></soap:Body></soap:Envelope>"",
                            ""header"": {
                                        ""Transfer-Encoding"": ""chunked"",
                                ""Server"": ""nginx/1.16.1"",
                                ""Connection"": ""keep-alive"",
                                ""Date"": ""Sat, 19 Dec 2020 15:22:46 GMT"",
                                ""Content-Type"": ""text/plain; charset=utf-8""
                            },
                            ""statusCode"": 200
                        }
                            }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1063", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_DuplicateValue_1733()
        {
            DispatcherMessage.EndPointResponse = @"
                        {
                            ""hasError"": false,
                            ""messageId"": 0,
                            ""referenceNumber"": ""116480953"",
                            ""errorCode"": 0,
                            ""count"": 0,
                            ""ott"": ""855393ce59b8a4c4"",
                            ""result"": {
                                        ""result"": ""<soap:Envelope xmlns:soap=\""http://schemas.xmlsoap.org/soap/envelope/\""><soap:Body><ns1:addInfoResponse xmlns:ns1=\""http://core.webservice.bank.banking.rahvar.nrdc.com/\""><return xmlns:ns2=\""http://core.webservice.bank.banking.rahvar.nrdc.com/\"" xmlns:ns3=\""http://webservice.inq.banking.rahvar.nrdc.com/\""><errorCode>400</errorCode><message>Record is duplicated</message><version>1.2</version></return></ns1:addInfoResponse></soap:Body></soap:Envelope>"",
                                ""header"": {
                                            ""Transfer-Encoding"": ""chunked"",
                                    ""Server"": ""nginx/1.16.1"",
                                    ""Connection"": ""keep-alive"",
                                    ""Date"": ""Sat, 19 Dec 2020 15:28:37 GMT"",
                                    ""Content-Type"": ""text/plain; charset=utf-8""
                                },
                                ""statusCode"": 200
                            }
                                }";


            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1733", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_DuplicateWithOtherBank_1733()
        {
            DispatcherMessage.EndPointResponse = @"                       
                        {
                            ""hasError"": false,
                            ""messageId"": 0,
                            ""referenceNumber"": ""116481094"",
                            ""errorCode"": 0,
                            ""count"": 0,
                            ""ott"": ""bb4fc191aecbb17c"",
                            ""result"": {
                                        ""result"": ""<soap:Envelope xmlns:soap=\""http://schemas.xmlsoap.org/soap/envelope/\""><soap:Body><ns1:addInfoResponse xmlns:ns1=\""http://core.webservice.bank.banking.rahvar.nrdc.com/\""><return xmlns:ns2=\""http://core.webservice.bank.banking.rahvar.nrdc.com/\"" xmlns:ns3=\""http://webservice.inq.banking.rahvar.nrdc.com/\""><errorCode>401</errorCode><message>Record is duplicated with other bank</message><version>1.2</version></return></ns1:addInfoResponse></soap:Body></soap:Envelope>"",
                                ""header"": {
                                            ""Transfer-Encoding"": ""chunked"",
                                    ""Server"": ""nginx/1.16.1"",
                                    ""Connection"": ""keep-alive"",
                                    ""Date"": ""Sat, 19 Dec 2020 15:32:49 GMT"",
                                    ""Content-Type"": ""text/plain; charset=utf-8""
                                },
                                ""statusCode"": 200
                            }
                                }";
                        
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1733", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }       
    }
}
