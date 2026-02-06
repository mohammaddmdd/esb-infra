using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.TopUp.PSP.ShopPinInquiry
{
    public class FlowTest : MediatorInitializer<Mediator.Psp.ShopPinInquiry.Mediator>
    {
        [Theory]
        [InlineData("", "", "")]
        [InlineData("", "123", "321")]
        [InlineData("token", "", "321")]
        [InlineData("token", "321", "")]
        [InlineData("token", "123", "d")]
        public async Task Mediator_BadRequest_BadRequest(string token, string invoiceId, string productCode)
        {
            DispatcherMessage.SetExtraValue("ShopServiceToken","token");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""Token"": """ + token + @""",  
                                                                    ""InvoiceId"": """ + invoiceId + @""",   
                                                                    ""ProductCode"": """ + productCode + @"""   
                                                                    }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_Success_Flow()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.Client.CryptographyResponsePublicKey = "<RSAKeyValue><Modulus>o05KQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03MlX2fpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6p5wa5w==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSuOOWGLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytfo0b+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXyZMtenWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPNF3jyXcnE=</D></RSAKeyValue>";
            DispatcherMessage.SetExtraValue("ShopServiceToken", "Bearer eyMhbGciOiJIUzI1NiJ9.eyJzdWIiOiJ0ZXN0X2xvYWQiLCJzY29wZXMiOiJST0xFX3JlcG9ydGVyIiwidXNlcklkIjozMzEsImlhdCI6MTYyMjU0NTI5NywiZXhwIjoxNjIyNTYzMjk3fQ.Qy7CmoVPY6CkimeZOWt5EWNru-2xQXDJECw8OmWalvU"); 
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""InvoiceId"": ""123"",   
                                                                    ""ProductCode"": ""93"",   
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                                    ""resultMsg"": ""موفق"",
                                                    ""resultCode"": ""0"",
                                                    ""requestTime"": ""2021/05/12 16:21:25"",
                                                    ""responseTime"": ""2021/05/12 16:21:25"",
                                                    ""invoiceId"": ""13131678344"",
                                                    ""data"": [
                                                        {
                                                            ""purchasedTime"": ""2021/05/12 15:57:01"",
                                                            ""expirationDate"": ""2022/01/01 00:00:00"",
                                                            ""code"": ""hyEF3Sj7K9KJqlcp8oWSlw=="",                                                            ""serialNumber"": ""12345""
                                                        }
                                                    ]
                                                }";
            DispatcherMessage.StatusCode = HttpStatusCode.OK;
            DispatcherMessage.IsSuccessStatusCode = true;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace('"', ' ').Replace(" ", "");

            Assert.Contains("RsCode:1", response );
        }

        [Fact]
        public async Task Mediator_Failed_Flow()
        {
            DispatcherMessage.Client.CryptographyResponsePublicKey = "<RSAKeyValue><Modulus>o05KQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03MlX2fpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6p5wa5w==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSuOOWGLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytfo0b+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXyZMtenWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPNF3jyXcnE=</D></RSAKeyValue>";
            DispatcherMessage.SetExtraValue("ShopServiceToken", "token");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""Token"": ""qjJbPVEfFnlKrTokaonPmM9RZ+OgemAF8CiWcOcSgFt827AwxyPRvcnKPliu3mn3YOYE57dbss6guSts56apZmDafpH4LkpimKxdOa1LA2T/3hztx0gLH+AMgl2GhTmWSHdHXChXLJTwYEmr+EqIC7z65EaB0vdgFS6DydzWYEyu8UGFx+6BSrJZtuLs2pBPDBlFeP6wj+KqVnLJDn7nb+s20ghZEGaKCaPcS6wjPLZYoH8dwPr88AEPWA+1n/QXOYTZT008vWuhz5osKpv72fOUxMesewzL6Ka2u3emzY3ISB+xOyiGKRjHJluQKYkTcF1bO33x6DIq1sU0us6X/HDeIth/loiBq6/tUyoDmeGy2+DOLFXfT7BGz7z1MZfovUGd/YBjE9RPdFUfjwNxAVEm4xTwitXprB/NJ1hNnDhTpeFW7RY9yUSshX27BZua7vL4kaSEjASZ/pUchH5zVox60mUuP2AEIQ1o1uJpKCTaUa88Q46XpuwKjdkc1jcA"",   
                                                                    ""InvoiceId"": ""123"",   
                                                                    ""ProductCode"": ""93"",   
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"{
                                                    ""resultMsg"": ""ناموفق"",
                                                    ""resultCode"": ""33500"",
                                                    ""requestTime"": ""2021/05/12 16:21:25"",
                                                    ""responseTime"": ""2021/05/12 16:21:25"",
                                                    ""invoiceId"": ""13131678344"",
                                                    ""data"": null
                                                }";
            DispatcherMessage.StatusCode = HttpStatusCode.OK;
            DispatcherMessage.IsSuccessStatusCode = true;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace('"', ' ').Replace(" ","");

            Assert.Contains("RsCode:2990", response);
        }
    }
}
