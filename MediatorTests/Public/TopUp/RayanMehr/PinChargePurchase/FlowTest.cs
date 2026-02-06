using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.TopUp.RayanMehr.PinChargePurchase
{
    public class FlowTest : MediatorInitializer<Mediator.RayanMehrPin.RMRegisterVoucher.Mediator>
    {

        [Theory]
        [InlineData(1, 0, 1, "11111111111111111111", "09215632541")]
        [InlineData(1, 1, 1, "111111111111", "09215632541")]
        [InlineData(1, 0, 1, "11111111111111111111", "09215632541000")]
        [InlineData(null, 1, 17, "11111111111111111111", "09215632541")]
        [InlineData(1, null, 17, "11111111111111111111", "09215632541")]
        [InlineData(1, 1, null, "11111111111111111111", "09215632541")]
        public async Task Mediator_InvalidData(long? refId, int? count, int? productId, string userTid, string mobileNum)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                                ""ReferenceId"": {refId},
                                                                ""NationalCode"": ""142536259"",
                                                                ""Count"": {count},
                                                                ""ProductId"": {productId},
                                                                ""UserTid"":{userTid},
                                                                ""MobileNumber"": {mobileNum}
                                                            }}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_SuccessfulResponse()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""ReferenceId"": 12366,
                                                                    ""NationalCode"": ""123456789"",
                                                                    ""Count"": 1,
                                                                    ""ProductId"": 17,
                                                                    ""UserTid"": """",
                                                                    ""MobileNumber"": ""09214536987""
                                                                }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:u=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
                                                        <s:Header>
                                                             <o:Security s:mustUnderstand=""1"" xmlns:o=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
                                                                 <u:Timestamp u:Id=""_0"">
                                                                     <u:Created>2021-04-28T07:21:29.674Z</u:Created>
                                                                     <u:Expires>2021-04-28T07:26:29.674Z</u:Expires>
                                                                 </u:Timestamp>
                                                             </o:Security>
                                                        </s:Header>
                                                        <s:Body>
                                                            <RegisterVoucherResponse xmlns=""http://tempuri.org/"">
                                                                <RegisterVoucherResult xmlns:a=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                    <a:ResultCode>0</a:ResultCode>
                                                                    <a:StatusCode>1</a:StatusCode>
                                                                    <a:TransactionId>1882487</a:TransactionId>
                                                                    <a:Vouchers xmlns:b=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.Entity"">
                                                                        <b:Voucher>
                                                                            <b:Pin>9356568054927744</b:Pin>
                                                                            <b:Serial>IR888834994350</b:Serial>
                                                                        </b:Voucher>
                                                                    </a:Vouchers>
                                                                </RegisterVoucherResult>
                                                            </RegisterVoucherResponse>
                                                        </s:Body>
                                                   </s:Envelope>";
            var client = await RequestManager.GetClientByIdAsync(DispatcherMessage.ClientId);
            DispatcherMessage.Client.CryptographyResponsePublicKey = client.CryptographyResponsePublicKey;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("EChargeId :1882487", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_FailedResponse_ResultCodeIsNotZero()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""ReferenceId"": 123,
                                                                    ""NationalCode"": ""123456789"",
                                                                    ""Count"": 1,
                                                                    ""ProductId"": 17,
                                                                    ""UserTid"": """",
                                                                    ""MobileNumber"": ""09214536987""
                                                                }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:u=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
                                                      <s:Header>
                                                         <o:Security s:mustUnderstand=""1"" xmlns:o=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
                                                            <u:Timestamp u:Id=""_0"">
                                                               <u:Created>2021-04-25T05:16:08.081Z</u:Created>
                                                               <u:Expires>2021-04-25T05:21:08.081Z</u:Expires>
                                                            </u:Timestamp>
                                                         </o:Security>
                                                      </s:Header>
                                                      <s:Body>
                                                         <RegisterVoucherResponse xmlns=""http://tempuri.org/"">
                                                            <RegisterVoucherResult xmlns:a=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                               <a:ResultCode>17</a:ResultCode>
                                                               <a:StatusCode>-2</a:StatusCode>
                                                               <a:TransactionId>0</a:TransactionId>
                                                               <a:Vouchers i:nil=""true"" xmlns:b=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.Entity""/>
                                                            </RegisterVoucherResult>
                                                         </RegisterVoucherResponse>
                                                      </s:Body>
                                                   </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :2078", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_FailedResponse_ResultCodeIsZero()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""ReferenceId"": 123,
                                                                    ""NationalCode"": ""123456789"",
                                                                    ""Count"": 1,
                                                                    ""ProductId"": 17,
                                                                    ""UserTid"": """",
                                                                    ""MobileNumber"": ""09214536987""
                                                                }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:u=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
                                                      <s:Header>
                                                         <o:Security s:mustUnderstand=""1"" xmlns:o=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
                                                            <u:Timestamp u:Id=""_0"">
                                                               <u:Created>2021-04-25T05:16:08.081Z</u:Created>
                                                               <u:Expires>2021-04-25T05:21:08.081Z</u:Expires>
                                                            </u:Timestamp>
                                                         </o:Security>
                                                      </s:Header>
                                                      <s:Body>
                                                         <RegisterVoucherResponse xmlns=""http://tempuri.org/"">
                                                            <RegisterVoucherResult xmlns:a=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                               <a:ResultCode>0</a:ResultCode>
                                                               <a:StatusCode>2</a:StatusCode>
                                                               <a:TransactionId>0</a:TransactionId>
                                                               <a:Vouchers i:nil=""true"" xmlns:b=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.Entity""/>
                                                            </RegisterVoucherResult>
                                                         </RegisterVoucherResponse>
                                                      </s:Body>
                                                   </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1978", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
