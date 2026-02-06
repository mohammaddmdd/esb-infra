using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.TopUp.RayanMehr.RMRevealVouchers
{
    public class FlowTest : MediatorInitializer<Mediator.RayanMehrPin.RMRevealVouchers.Mediator>
    {

        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""ReferenceId"":2520,	                   
                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:u=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
                                                   <s:Header>
                                                      <o:Security s:mustUnderstand=""1"" xmlns:o=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
                                                         <u:Timestamp u:Id=""_0"">
                                                            <u:Created>2021-05-05T05:19:47.259Z</u:Created>
                                                            <u:Expires>2021-05-05T05:24:47.259Z</u:Expires>
                                                         </u:Timestamp>
                                                      </o:Security>
                                                   </s:Header>
                                                   <s:Body>
                                                      <RevealVouchersResponse xmlns=""http://tempuri.org/"">
                                                         <RevealVouchersResult xmlns:a=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                            <a:ResultCode>0</a:ResultCode>
                                                            <a:StatusCode>1</a:StatusCode>
                                                            <a:TransactionId>2015510</a:TransactionId>
                                                            <a:Vouchers xmlns:b=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.Entity"">
                                                               <b:Voucher>
                                                                  <b:Pin>0281046550537715</b:Pin>
                                                                  <b:Serial>1219903000576159</b:Serial>
                                                               </b:Voucher>
                                                            </a:Vouchers>
                                                         </RevealVouchersResult>
                                                      </RevealVouchersResponse>
                                                   </s:Body>
                                                </s:Envelope>";
            DispatcherMessage.Client.CryptographyResponsePublicKey = "<RSAKeyValue><Modulus>h2jdQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03Mhg7hpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6phgraw==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSugsedLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytplof+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXylkbgeWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPhytgyXcnE=</D></RSAKeyValue>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_invalidData_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_ValidData_Failed()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""ReferenceId"":25253,	                   
                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:u=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
                                                   <s:Header>
                                                      <o:Security s:mustUnderstand=""1"" xmlns:o=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
                                                         <u:Timestamp u:Id=""_0"">
                                                            <u:Created>2021-05-05T05:00:52.913Z</u:Created>
                                                            <u:Expires>2021-05-05T05:05:52.913Z</u:Expires>
                                                         </u:Timestamp>
                                                      </o:Security>
                                                   </s:Header>
                                                   <s:Body>
                                                      <RevealVouchersResponse xmlns=""http://tempuri.org/"">
                                                         <RevealVouchersResult xmlns:a=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                            <a:ResultCode>116</a:ResultCode>
                                                            <a:StatusCode>2</a:StatusCode>
                                                            <a:TransactionId>0</a:TransactionId>
                                                            <a:Vouchers i:nil=""true"" xmlns:b=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.Entity""/>
                                                         </RevealVouchersResult>
                                                      </RevealVouchersResponse>
                                                   </s:Body>
                                                </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
