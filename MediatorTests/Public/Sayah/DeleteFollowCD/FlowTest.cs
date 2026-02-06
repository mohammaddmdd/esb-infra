using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sayah.DeleteFollowCD
{
    public class FlowTest : MediatorInitializer<Mediator.Sayah.DeleteFollowCD.Mediator>
    {
        [Fact]
        public async Task Mdiator_validData_success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	""BankCode"":""57"",
	""FollowCode"":""123456""
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
   <s:Body>
      <DeleteFollowCDResponse xmlns=""http://tempuri.org/"">
         <DeleteFollowCDResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
            <a:Errors/>
            <a:HasError>false</a:HasError>
            <a:ReturnValue>true</a:ReturnValue>
         </DeleteFollowCDResult>
      </DeleteFollowCDResponse>
   </s:Body>
</s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mdiator_InvalidData_ThrowException1038()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	""BankCode"":"""",
	""FollowCode"":""123456""
}");

           await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task Mdiator_InvalidData_WithErrorList()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.RequestHeaders.Add("ErrorList", new string[] { "True" });
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	""BankCode"":""57"",
	""FollowCode"":""123456""
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
  <s:Body>
     <DeleteFollowCDResponse xmlns=""http://tempuri.org/"">
        <DeleteFollowCDResult xmlns:a=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
           <a:Errors>
              <a:Error>
                 <a:ErrorCd>110</a:ErrorCd>
                 <a:ErrorDsc>شماره پیگیری در سیستم وجود ندارد یا مربوط به بانک شما نمی باشد</a:ErrorDsc>
              </a:Error>
           </a:Errors>
           <a:HasError>true</a:HasError>
           <a:ReturnValue>false</a:ReturnValue>
        </DeleteFollowCDResult>
     </DeleteFollowCDResponse>
   </s:Body>
</s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("ErrorList :[{", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

    }
}
