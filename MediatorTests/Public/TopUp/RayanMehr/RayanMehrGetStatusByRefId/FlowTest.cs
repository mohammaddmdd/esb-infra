using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.TopUp.RayanMehr.RayanMehrGetStatusByRefId
{
    public class FlowTest : MediatorInitializer<Mediator.RayanMehrGetStatusByRefId.Mediator>
    {
        [Fact]
        public async Task Mediator_validaData_success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ReferenceId"":1255878}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:u=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
   <s:Header>
      <o:Security s:mustUnderstand=""1"" xmlns:o=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
         <u:Timestamp u:Id=""_0"">
            <u:Created>2020-11-19T11:10:26.272Z</u:Created>
            <u:Expires>2020-11-19T11:15:26.272Z</u:Expires>
         </u:Timestamp>
      </o:Security>
   </s:Header>
   <s:Body>
      <GetStatusResponse xmlns=""http://tempuri.org/"">
         <GetStatusResult xmlns:a=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
            <a:OperationTransactionId>j07KPaqjFXVNcHarxTUQ</a:OperationTransactionId>
            <a:ResultCode>0</a:ResultCode>
            <a:StatusCode>1</a:StatusCode>
            <a:TransactionId>1</a:TransactionId>
            <a:TransactionResultCode>0</a:TransactionResultCode>
            <a:TransactionStatusCode>1</a:TransactionStatusCode>
         </GetStatusResult>
      </GetStatusResponse>
   </s:Body>
</s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("OprationTid : j07KPaqjFXVNcHarxTUQ", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_ValidData_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ReferenceId"":1255878}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:u=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
   <s:Header>
      <o:Security s:mustUnderstand=""1"" xmlns:o=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
         <u:Timestamp u:Id=""_0"">
            <u:Created>2020-11-19T11:10:56.460Z</u:Created>
            <u:Expires>2020-11-19T11:15:56.460Z</u:Expires>
         </u:Timestamp>
      </o:Security>
   </s:Header>
   <s:Body>
      <GetStatusResponse xmlns=""http://tempuri.org/"">
         <GetStatusResult xmlns:a=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
            <a:OperationTransactionId i:nil=""true""/>
            <a:ResultCode>110</a:ResultCode>
            <a:StatusCode>2</a:StatusCode>
            <a:TransactionId i:nil=""true""/>
            <a:TransactionResultCode>0</a:TransactionResultCode>
            <a:TransactionStatusCode>0</a:TransactionStatusCode>
         </GetStatusResult>
      </GetStatusResponse>
   </s:Body>
</s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidaInput_ThrowExcption()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""ReferenceId"":}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
    }

}
