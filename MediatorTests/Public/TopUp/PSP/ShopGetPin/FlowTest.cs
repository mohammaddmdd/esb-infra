using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.TopUp.PSP.ShopGetPin

{
    public class FlowTest : MediatorInitializer<Mediator.Psp.ShopGetPin.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"": ""C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520"",
                ""InvoiceId"": ""558710645294"",
                ""PinCount"":1,
                ""ProductCode"": ""200094"",
                ""Amount"": ""20000"",
                ""CardNumber"": ""6104335525659865"",
                ""TransactionDate"": """",
                ""ReferenceNumber"": """",
                ""TraceNumber"": """",
                ""Merchant"": {
                            ""MerchantCode"": ""123"",
                            ""CategoryCode"": """",
                            ""TerminalType"": """",
                            ""TerminalTypeName"": """",
                            ""TerminalCode"": """",
                            ""Ip"": """"
                        },
                        ""OtherParams"": {
                            ""NationalCode"": ""1234567891""
                        }
            }");
            DispatcherMessage.Client.CryptographyResponsePublicKey = "<RSAKeyValue><Modulus>o05KQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03MlX2fpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6p5wa5w==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSuOOWGLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytfo0b+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXyZMtenWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPNF3jyXcnE=</D></RSAKeyValue>";
            DispatcherMessage.SetExtraValue("ShopServiceToken", "eyMhbGciOiJIUzI1NiJ9.eyJzdWIiOiJ0ZXN0X2xvYWQiLCJzY29wZXMiOiJST0xFX3JlcG9ydGVyIiwidXNlcklkIjozMzEsImlhdCI6MTYyMjU0NTI5NywiZXhwIjoxNjIyNTYzMjk3fQ.Qy7CmoVPY6CkimeZOWt5EWNru-2xQXDJECw8OmWalvU"); await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
                                                    ""resultMsg"": ""موفق"",
                                                    ""resultCode"": ""0"",
                                                    ""requestTime"": ""2021/05/12 15:19:57"",
                                                    ""responseTime"": ""2021/05/12 15:19:57"",
                                                    ""invoiceId"": ""13131678342"",
                                                    ""data"": [                                                       
                                                        {
                                                            ""purchasedTime"": ""Wed May 12 15:19:57 IRDT 2021"",
                                                            ""expirationDate"": ""2022/01/01 00:00:00"",
                                                            ""code"": ""hyEF3Sj7K9KJqlcp8oWSlw=="",
                                                            ""serialNumber"": ""12345""
                                                        }
                                                    ]
                                                   }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [InlineData("", "558710645294", "200094", 1, "2021/05/28 17:40:50", "13")]
        [InlineData("C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520", "", "200094", 1, "", "13")]
        [InlineData("C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520", "558710645294", "", 1, "", "13")]
        [InlineData("C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520", "558710645294", "200094", 51, "", "13")]
        [InlineData("C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520", "558710645294", "200094", 1, "2021/05/28 17:40:50", "13000")]
        public async Task Mediator_InvalidData_throwException(string trxId, string invId, string prdCd, int cnt, string date, string trmnlTpe)
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                ""TransactionId"": ""{trxId}"",
                ""InvoiceId"": ""{invId}"",
                ""PinCount"":{cnt},
                ""ProductCode"": ""{prdCd}"",
                ""Amount"": ""20000"",
                ""CardNumber"": ""6104335525659865"",
                ""TransactionDate"": ""{date}"",
                ""ReferenceNumber"": """",
                ""TraceNumber"": """",
                ""Merchant"": {{
                            ""MerchantCode"": ""123"",
                            ""CategoryCode"": """",
                            ""TerminalType"": ""{trmnlTpe}"",
                            ""TerminalTypeName"": """",
                            ""TerminalCode"": """",
                            ""Ip"": """"
                        }},
                        ""OtherParams"": {{
                            ""NationalCode"": ""1234567891""
                        }}
            }}");
            DispatcherMessage.SetExtraValue("ShopServiceToken", "Bearer ShopTokenSample");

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
                ""InvoiceId"": ""558710645294"",
                ""PinCount"":1,
                ""ProductCode"": ""200094"",
                ""Amount"": ""20000"",
                ""CardNumber"": ""6104335525659865"",
                ""TransactionDate"": """",
                ""ReferenceNumber"": """",
                ""TraceNumber"": """",
                ""Merchant"": {
                            ""MerchantCode"": ""123"",
                            ""CategoryCode"": """",
                            ""TerminalType"": """",
                            ""TerminalTypeName"": """",
                            ""TerminalCode"": """",
                            ""Ip"": """"
                        },
                        ""OtherParams"": {
                            ""NationalCode"": ""1234567891""
                        }
            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.IsSuccessStatusCode = false;
            DispatcherMessage.EndPointResponse = @"{""timestamp"":""2021-01-26T14:48:31.284+00:00"",""status"":400,""error"":""Bad Request"",""message"":"""",""path"":""/shop-GetPin""}";
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_InvalidCardNumber()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                ""TransactionId"": ""C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520"",
                ""InvoiceId"": ""558710645294"",
                ""PinCount"":1,
                ""ProductCode"": ""200094"",
                ""Amount"": ""20000"",
                ""CardNumber"": ""61043355256598"",
                ""TransactionDate"": """",
                ""ReferenceNumber"": """",
                ""TraceNumber"": """",
                ""Merchant"": {
                            ""MerchantCode"": ""123"",
                            ""CategoryCode"": """",
                            ""TerminalType"": """",
                            ""TerminalTypeName"": """",
                            ""TerminalCode"": """",
                            ""Ip"": """"
                        },
                        ""OtherParams"": {
                            ""NationalCode"": ""1234567891""
                        }
            }");
            DispatcherMessage.SetExtraValue("ShopServiceToken", "Bearer ShopTokenSample");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"
                                                    {
                                                        ""resultMsg"": ""card number format is not valid"",
                                                        ""resultCode"": ""31500"",
                                                        ""requestTime"": ""2021/05/12 15:24:56"",
                                                        ""responseTime"": ""2021/05/12 15:24:56"",
                                                        ""invoiceId"": ""13131678342"",
                                                        ""data"": null
                                                    }";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1675", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_DecryptCode()
        {
            DispatcherMessage.Client.CryptographyResponsePublicKey = "<RSAKeyValue><Modulus>o05KQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03MlX2fpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6p5wa5w==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSuOOWGLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytfo0b+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXyZMtenWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPNF3jyXcnE=</D></RSAKeyValue>";
            DispatcherMessage.SetExtraValue("ShopServiceToken", "eyMhbGciOiJIUzI1NiJ9.eyJzdWIiOiJ0ZXN0X2xvYWQiLCJzY29wZXMiOiJST0xFX3JlcG9ydGVyIiwidXNlcklkIjozMzEsImlhdCI6MTYyMjU0NTI5NywiZXhwIjoxNjIyNTYzMjk3fQ.Qy7CmoVPY6CkimeZOWt5EWNru-2xQXDJECw8OmWalvU");
            DispatcherMessage.EndPointResponse = @"{""resultMsg"":""موفق"",""resultCode"":""0"",""requestTime"":""2021/05/31 14:13:31"",""responseTime"":""2021/05/31 14:13:31"",""invoiceId"":""769711646221"",""data"":[{""purchasedTime"":""Mon May 31 14:13:31 IRDT 2021"",""expirationDate"":""2028/09/11 23:59:59"",""code"":""hyEF3Sj7K9KJqlcp8oWSlw=="",""serialNumber"": ""12345""}]}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
