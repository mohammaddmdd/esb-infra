using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.TopUp.RayanMehr.RayanMehrRegisterTopup
{
    public class FlowTest : MediatorInitializer<Mediator.RayanMehrRegisterTopup.Mediator>
    {

        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""ReferenceId"":1255878,
	                    ""MobileNumber"":""09331111130"",
	                    ""NationalCode"":""0011111800"",
	                    ""Amount"":10000,
	                    ""ProductId"":3,
	                    ""UserTid"":""E11111c2c404842709ed""
                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:u=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd""><s:Header><o:Security s:mustUnderstand=""1"" xmlns:o=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd""><u:Timestamp u:Id=""_0""><u:Created>2020-11-25T10:48:59.588Z</u:Created><u:Expires>2020-11-25T10:53:59.588Z</u:Expires></u:Timestamp></o:Security></s:Header><s:Body><RegisterTopupResponse xmlns=""http://tempuri.org/""><RegisterTopupResult xmlns:a=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance""><a:OperatorTransactionId>2550317466384597</a:OperatorTransactionId><a:ResultCode>0</a:ResultCode><a:StatusCode>1</a:StatusCode><a:TransactionId>18</a:TransactionId></RegisterTopupResult></RegisterTopupResponse></s:Body></s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("EChargeId : 18", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_invalidData_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""ReferenceId"":1255878,
	                    ""MobileNumber"":""0933111113333"",
	                    ""NationalCode"":""00111118000"",
	                    ""Amount"":10000,
	                    ""ProductId"":3,
	                    ""UserTid"":""E11111c2c404842709e""
                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }

        [Fact]
        public async Task Mediator_ValidData_Falied()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	                    ""ReferenceId"":1255878,
	                    ""MobileNumber"":""09331111130"",
	                    ""NationalCode"":""0011111800"",
	                    ""Amount"":10000,
	                    ""ProductId"":3,
	                    ""UserTid"":""E11111c2c404842709ed""
                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:u=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd""><s:Header><o:Security s:mustUnderstand=""1"" xmlns:o=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd""><u:Timestamp u:Id=""_0""><u:Created>2020-11-25T10:47:53.307Z</u:Created><u:Expires>2020-11-25T10:52:53.307Z</u:Expires></u:Timestamp></o:Security></s:Header><s:Body><RegisterTopupResponse xmlns=""http://tempuri.org/""><RegisterTopupResult xmlns:a=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance""><a:OperatorTransactionId i:nil=""true""/><a:ResultCode>19</a:ResultCode><a:StatusCode>-2</a:StatusCode><a:TransactionId>16</a:TransactionId></RegisterTopupResult></RegisterTopupResponse></s:Body></s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("Message : محصول صحیح نمی باشد", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
    }
}
