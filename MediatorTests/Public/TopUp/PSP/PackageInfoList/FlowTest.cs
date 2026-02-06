using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.TopUp.PSP.PackageInfoList

{
    public class FlowTest : MediatorInitializer<Mediator.Psp.PackageInfoList.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                ""TransactionId"": ""C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520"",
                                                ""Max"": 10,
                                                ""CallNetwork"": """",
                                                ""Description"": """",
                                                ""Duration"": null,
                                                ""NightTraffic"": """",
                                                ""OperatorCode"": null,
                                                ""PackageTimeCode"": null,
                                                ""Price"": null,
                                                ""PriceWithTax"": null,
                                                ""ProductCode"": """",
                                                ""SellRate"": null,
                                                ""SimType"": null,
                                                ""Traffic"": null
                                            }");
            DispatcherMessage.SetExtraValue("ShopServiceToken", "ShopTokenSample");
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();           
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                                                    ""counts"": 593,
                                                    ""statusCode"": 0,
                                                    ""statusDesc"": ""Successful"",
                                                    ""result"": [        
                                                        {
                                                            ""id"": 307301284,
                                                            ""operatorCode"": ""3"",
                                                            ""operatorName"": ""RTL Rightel"",
                                                            ""productCode"": ""94024"",
                                                            ""packageTimeCode"": 1,
                                                            ""packageTime"": ""روزانه"",
                                                            ""duration"": ""15"",
                                                            ""traffic"": ""500"",
                                                            ""nightTraffic"": null,
                                                            ""callNetwork"": null,
                                                            ""price"": 79000,
                                                            ""priceWithTax"": 86110,
                                                            ""simType"": 2,
                                                            ""simTypeDesc"": ""اعتباری"",
                                                            ""description"": ""15روزه 500 مگابایت\r\n"",
                                                            ""responseDate"": null,
                                                            ""sellRate"": null,
                                                            ""otherParams"": null,
                                                            ""giftTraffic"": null
                                                        },
                                                        {
                                                            ""id"": 307303619,
                                                            ""operatorCode"": ""3"",
                                                            ""operatorName"": ""RTL Rightel"",
                                                            ""productCode"": ""94057"",
                                                            ""packageTimeCode"": 1,
                                                            ""packageTime"": ""روزانه"",
                                                            ""duration"": ""180"",
                                                            ""traffic"": ""153600 "",
                                                            ""nightTraffic"": null,
                                                            ""callNetwork"": null,
                                                            ""price"": 1300000,
                                                            ""priceWithTax"": 1417000,
                                                            ""simType"": 2,
                                                            ""simTypeDesc"": ""اعتباری"",
                                                            ""description"": ""  180روزه (55 گیگابایت)\r\n"",
                                                            ""responseDate"": null,
                                                            ""sellRate"": null,
                                                            ""otherParams"": null,
                                                            ""giftTraffic"": null
                                                        },
                                                        {
                                                            ""id"": 307367054,
                                                            ""operatorCode"": ""3"",
                                                            ""operatorName"": ""RTL Rightel"",
                                                            ""productCode"": ""3070"",
                                                            ""packageTimeCode"": 1,
                                                            ""packageTime"": ""روزانه"",
                                                            ""duration"": ""3"",
                                                            ""traffic"": ""150"",
                                                            ""nightTraffic"": null,
                                                            ""callNetwork"": null,
                                                            ""price"": 33000,
                                                            ""priceWithTax"": 35970,
                                                            ""simType"": 2,
                                                            ""simTypeDesc"": ""اعتباری"",
                                                            ""description"": ""3روزه 150 مگابایت\r\n"",
                                                            ""responseDate"": null,
                                                            ""sellRate"": null,
                                                            ""otherParams"": null,
                                                            ""giftTraffic"": null
                                                        },
                                                        {
                                                            ""id"": 227772639,
                                                            ""operatorCode"": ""1"",
                                                            ""operatorName"": ""MTN Irancell"",
                                                            ""productCode"": ""1001"",
                                                            ""packageTimeCode"": 1,
                                                            ""packageTime"": ""روزانه"",
                                                            ""duration"": ""7"",
                                                            ""traffic"": ""14336"",
                                                            ""nightTraffic"": null,
                                                            ""callNetwork"": null,
                                                            ""price"": 325000,
                                                            ""priceWithTax"": 354250,
                                                            ""simType"": 2,
                                                            ""simTypeDesc"": ""اعتباری"",
                                                            ""description"": ""بسته هفتگی 14 گیگا بایتی اعتباریTDD"",
                                                            ""responseDate"": null,
                                                            ""sellRate"": 1,
                                                            ""otherParams"": null,
                                                            ""giftTraffic"": null
                                                        },
                                                        {
                                                            ""id"": 227914014,
                                                            ""operatorCode"": ""1"",
                                                            ""operatorName"": ""MTN Irancell"",
                                                            ""productCode"": ""1004"",
                                                            ""packageTimeCode"": 1,
                                                            ""packageTime"": ""روزانه"",
                                                            ""duration"": ""30"",
                                                            ""traffic"": ""16384"",
                                                            ""nightTraffic"": null,
                                                            ""callNetwork"": null,
                                                            ""price"": 355000,
                                                            ""priceWithTax"": 386950,
                                                            ""simType"": 2,
                                                            ""simTypeDesc"": ""اعتباری"",
                                                            ""description"": ""بسته 30 روزه 16گیگا بایتی اعتباری TDD\r\n"",
                                                            ""responseDate"": null,
                                                            ""sellRate"": 1,
                                                            ""otherParams"": null,
                                                            ""giftTraffic"": null
                                                        }
                                                    ]
                                                }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [InlineData("", 100)]
        [InlineData("C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520", 1000)]
        public async Task Mediator_InvalidData_throwException(string trxId, int max)
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                ""TransactionId"": ""{trxId}"",
                                                ""Max"": {max},
                                                ""CallNetwork"": """",
                                                ""Description"": """",
                                                ""Duration"": null,
                                                ""NightTraffic"": """",
                                                ""OperatorCode"": null,
                                                ""PackageTimeCode"": null,
                                                ""Price"": null,
                                                ""PriceWithTax"": null,
                                                ""ProductCode"": """",
                                                ""SellRate"": null,
                                                ""SimType"": null,
                                                ""Traffic"": null
                                            }}");
            DispatcherMessage.SetExtraValue("ShopServiceToken", "Bearer ShopTokenSample");
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_TokenHasNotBeenAdded()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                ""TransactionId"": ""C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520"",
                                                ""Max"": 10,
                                                ""CallNetwork"": """",
                                                ""Description"": """",
                                                ""Duration"": null,
                                                ""NightTraffic"": """",
                                                ""OperatorCode"": null,
                                                ""PackageTimeCode"": null,
                                                ""Price"": null,
                                                ""PriceWithTax"": null,
                                                ""ProductCode"": """",
                                                ""SellRate"": null,
                                                ""SimType"": null,
                                                ""Traffic"": null
                                            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = @"{""timestamp"":""2021-01-26T14:48:31.284+00:00"",""status"":400,""error"":""Bad Request"",""message"":"""",""path"":""/shop-GetPin""}";
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_InvalidOperatorCode()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                ""TransactionId"": ""C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520"",
                                                ""Max"": 10,
                                                ""CallNetwork"": """",
                                                ""Description"": """",
                                                ""Duration"": null,
                                                ""NightTraffic"": """",
                                                ""OperatorCode"": 10000,
                                                ""PackageTimeCode"": null,
                                                ""Price"": null,
                                                ""PriceWithTax"": null,
                                                ""ProductCode"": """",
                                                ""SellRate"": null,
                                                ""SimType"": null,
                                                ""Traffic"": null
                                            }");
            DispatcherMessage.SetExtraValue("ShopServiceToken", "Bearer ShopTokenSample");
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""counts"":0,""statusCode"":0,""statusDesc"":""Successful"",""result"":[]}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}