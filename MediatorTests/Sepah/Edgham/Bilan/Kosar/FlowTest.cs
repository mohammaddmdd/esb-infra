using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Edgham.BilanProxy.Models;
using ProxyInputBilan = Mediator.Ex.Edgham.BilanProxy.Models.Bilan;
using AggregatorInputBilan = Mediator.Ex.Edgham.BilanAggregator.Models.Bilan;
using Mediator.Ex.Edgham.BilanAggregator.Models;

namespace MediatorTests.Sepah.Edgham.Bilan.Kosar
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.Edgham.KosarBilan.Mediator>
    {
        #region Properties

        public Mediator.Ex.Edgham.BilanProxy.Mediator Proxy =>
            (Mediator.Ex.Edgham.BilanProxy.Mediator)Activator.CreateInstance(typeof(Mediator.Ex.Edgham.BilanProxy.Mediator));

        public Mediator.Ex.Edgham.BilanAggregator.Mediator Aggregator =>
           (Mediator.Ex.Edgham.BilanAggregator.Mediator)Activator.CreateInstance(typeof(Mediator.Ex.Edgham.BilanAggregator.Mediator));

        public static IEnumerable<object[]> ProxyTestData;

        public static IEnumerable<object[]> KosarTestData;

        #endregion

        #region Constructor

        static FlowTest()
        {
            KosarTestData = new List<object[]>
            {               
                //BranchCode
                new object[] { new InputRequest()
                {
                    BranchCode = "",
                    Ip = "10.126.18.67",
                    DateBilan = "1400/04/31",
                    Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
                }.ToJson() },
               
                //Ip
                new object[] { new InputRequest()
                {
                    BranchCode = "144",
                    Ip = "",
                    DateBilan = "1400/04/31",
                    Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
                }.ToJson() },
                
                //DateBilan
                new object[] { new InputRequest()
                {
                    BranchCode = "144",
                    Ip = "10.126.18.67",
                    DateBilan = "",
                    Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
                }.ToJson() },

                new object[] { new InputRequest()
                {
                    BranchCode = "144",
                    Ip = "10.126.18.67",
                    DateBilan = "14000431",
                    Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
                }.ToJson() },

                new object[] { new InputRequest()
                {
                    BranchCode = "144",
                    Ip = "10.126.18.67",
                    DateBilan = "1400/04/32",
                    Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
                }.ToJson() },
               
                //BilanCode
                new object[] { new InputRequest()
                {
                    BranchCode = "144",
                    Ip = "10.126.18.67",
                    DateBilan = "1400/04/31",
                    Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
                }.ToJson() },
                
                //Bilans
                new object[] { new InputRequest()
                {
                    BranchCode = "144",
                    Ip = "10.126.18.67",
                    DateBilan = "1400/04/31",
                    Bilans = new List<ProxyInputBilan>()
                }.ToJson() },               

                //ValidData
                //new object[] { new InputRequest()
                //{
                //    BranchCode = "144",
                //    Ip = "10.126.18.67",
                //    DateBilan = "1400/04/31",
                //    Bilans = new List<ProxyInputBilan>
                //    {
                //         new ProxyInputBilan()
                //         {
                //              BankCode = 73,
                //              BilanCode = "1121004515",
                //              Amount = "1000",
                //              Arz = "IRR"
                //         },
                //          new ProxyInputBilan()
                //         {
                //              BankCode = 73,
                //              BilanCode = "1170000215",
                //              Amount = "2000",
                //              Arz = "IRR"
                //         }
                //    }
                //}.ToJson() },
            };

            ProxyTestData = KosarTestData.Append(
                //BankCode
                new object[] { new InputRequest()
                {
                    BranchCode = "144",
                    Ip = "10.126.18.67",
                    DateBilan = "1400/04/31",
                    Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 90,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
                }.ToJson() });
        }

        #endregion

        [Theory]
        [MemberData(nameof(ProxyTestData))]
        public async Task ProxyMediator_InvalidData_throwException(string testData)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Proxy.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Theory]
        [MemberData(nameof(KosarTestData))]
        public async Task KosarMediator_InvalidData_throwException(string testData)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }


        [Fact]
        public async Task Mediator_SuccessResponse()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest()
            {
                BranchCode = "144",
                Ip = "10.126.18.67",
                DateBilan = "1400/04/31",
                Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
            }.ToJson());

            await Proxy.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                    ""bilans"": [
                                        {
                                            ""bilanCode"": 1121004515,
                                            ""amount"": 1771,
                                            ""arz"": ""IRR""
                                        },
                                        {
                                            ""bilanCode"": 1170000215,
                                            ""amount"": 794686,
                                            ""arz"": ""IRR""
                                        }
                                    ],
                                    ""branchCode"": 144,
                                    ""dateBilan"": ""1400/04/31"",
                                    ""operationStatusCode"": 0,
                                    ""messagePersian"": ""عمليات موفق"",
                                    ""messageEnglish"": ""OK"",
                                    ""uid"": ""69f8d846-a751-3a6d-81ea-d332a7bbbbbbb""
                                }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Aggregator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);
            Assert.Contains("ErrorOccurredBank:null", response);
        }

        [Fact]
        public async Task Mediator_NoResponseFromServiceProvider()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest()
            {
                BranchCode = "144",
                Ip = "10.126.18.67",
                DateBilan = "1400/04/31",
                Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
            }.ToJson());

            await Proxy.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.ServiceUnavailable;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Aggregator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);
            Assert.Contains("ErrorOccurredBank:[73]", response);
            Assert.Contains("Bilans:null", response);
        }

        [Fact]
        public async Task Mediator_TimeOutFromServiceProvider()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest()
            {
                BranchCode = "144",
                Ip = "10.126.18.67",
                DateBilan = "1400/04/31",
                Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
            }.ToJson());

            await Proxy.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.RequestTimeout;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            await Aggregator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);
            Assert.Contains("ErrorOccurredBank:[73]", response);
            Assert.Contains("Bilans:null", response);
        }

        [Fact]
        public async Task Mediator_SuccessResponseFromKosar_TimeOutFromGhavamin()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest()
            {
                BranchCode = "144",
                Ip = "10.126.18.67",
                DateBilan = "1400/04/31",
                Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
            }.ToJson());

            await Proxy.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                    ""bilans"": [
                                        {
                                            ""bilanCode"": 1121004515,
                                            ""amount"": 1771,
                                            ""arz"": ""IRR""
                                        },
                                        {
                                            ""bilanCode"": 1170000215,
                                            ""amount"": 794686,
                                            ""arz"": ""IRR""
                                        }
                                    ],
                                    ""branchCode"": 144,
                                    ""dateBilan"": ""1400/04/31"",
                                    ""operationStatusCode"": 0,
                                    ""messagePersian"": ""عمليات موفق"",
                                    ""messageEnglish"": ""OK"",
                                    ""uid"": ""69f8d846-a751-3a6d-81ea-d332a7bbbbbbb""
                                }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.SetExtraValue("Response-Ghavamin", new InternalRequest()
            {
                RsCode = 804,
                IsSuccess = false,
                Message = "مدت زمان پردازش پیام منقضی شده است",
                ResultData = new InternalResultData()
                {
                    ErrorOccurredBank = 52,
                }
            }.ToJson());

            await Aggregator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);
            Assert.Contains("ErrorOccurredBank:[52]", response);
            Assert.DoesNotContain("Bilans:null", response);
        }

        [Fact]
        public async Task Mediator_UnsuccessResponseFromKosar_TimeOutFromGhavamin()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest()
            {
                BranchCode = "144",
                Ip = "10.126.18.67",
                DateBilan = "1400/04/31",
                Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
            }.ToJson());

            await Proxy.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @" {
                                                        ""bilans"": null,
                                                        ""branchCode"": 144,
                                                        ""dateBilan"": ""1400/04/31"",
                                                        ""operationStatusCode"": -1,
                                                        ""messagePersian"": ""نام بانک صحيح نمي باشد"",
                                                        ""messageEnglish"": ""INVALID BANK NAME"",
                                                        ""uid"": ""69f8d846-a751-3a6d-81ea-d332a7bbbbbbb""
                                                    }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.SetExtraValue("Response-Ghavamin", new InternalRequest()
            {
                RsCode = 804,
                IsSuccess = false,
                Message = "مدت زمان پردازش پیام منقضی شده است",
                ResultData = new InternalResultData()
                {
                    ErrorOccurredBank = 52,
                }
            }.ToJson());

            await Aggregator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);
            Assert.Contains("ErrorOccurredBank:[52,73]", response);
            Assert.Contains("Bilans:null", response);
        }

        [Fact]
        public async Task Mediator_ServiceUnavailableFromKosar_TimeOutFromGhavamin()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest()
            {
                BranchCode = "144",
                Ip = "10.126.18.67",
                DateBilan = "1400/04/31",
                Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
            }.ToJson());

            await Proxy.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.ServiceUnavailable;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.SetExtraValue("Response-Ghavamin", new InternalRequest()
            {
                RsCode = 804,
                IsSuccess = false,
                Message = "مدت زمان پردازش پیام منقضی شده است",
                ResultData = new InternalResultData()
                {
                    ErrorOccurredBank = 52,
                }
            }.ToJson());

            await Aggregator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);
            Assert.Contains("ErrorOccurredBank:[52,73]", response);
            Assert.Contains("Bilans:null", response);
        }

        [Fact]
        public async Task Mediator_SuccessResponseFromKosar_SuccessResponseFromGhavamin()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest()
            {
                BranchCode = "144",
                Ip = "10.126.18.67",
                DateBilan = "1400/04/31",
                Bilans = new List<ProxyInputBilan>
                    {
                         new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1121004515",
                              Amount = "1000",
                              Arz = "IRR"
                         },
                          new ProxyInputBilan()
                         {
                              BankCode = 73,
                              BilanCode = "1170000215",
                              Amount = "2000",
                              Arz = "IRR"
                         }
                    }
            }.ToJson());

            await Proxy.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                    ""bilans"": [
                                        {
                                            ""bilanCode"": 1121004515,
                                            ""amount"": 1771,
                                            ""arz"": ""IRR""
                                        },
                                        {
                                            ""bilanCode"": 1170000215,
                                            ""amount"": 794686,
                                            ""arz"": ""IRR""
                                        }
                                    ],
                                    ""branchCode"": 144,
                                    ""dateBilan"": ""1400/04/31"",
                                    ""operationStatusCode"": 0,
                                    ""messagePersian"": ""عمليات موفق"",
                                    ""messageEnglish"": ""OK"",
                                    ""uid"": ""69f8d846-a751-3a6d-81ea-d332a7bbbbbbb""
                                }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.SetExtraValue("Response-Ghavamin", new InternalRequest()
            {
                RsCode = 1,
                IsSuccess = true,
                Message = "عمليات با موفقيت انجام شد",
                ResultData = new InternalResultData()
                {
                    Bilans = new List<AggregatorInputBilan>()
                     {
                          new AggregatorInputBilan()
                          {
                                BankCode = 52,
                                BilanCode = "123456",
                                Amount = "1000",
                                Arz = "IRR"
                          }
                     }
                }
            }.ToJson());

            await Aggregator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains("RsCode:1", response);
            Assert.Contains("IsSuccess:true", response);
            Assert.Contains("ErrorOccurredBank:null", response);
            Assert.DoesNotContain("Bilans:null", response);
        }
    }
}