using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Ipg.GetCardInformationToSheba
{
    public class FlowTest : MediatorInitializer<Mediator.Ipg.GetCardInformationToSheba.Mediator>
    {
        [Fact]
        public async Task Mediator_validaData_success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	            ""MerchantCode"":1024,
	            ""TerminalCode"":1,
	            ""CardNumber"":""5022291087549612"",
	            ""ClientIP"":""127.0.0.1"",
	            ""Email"":""m@t.com"",
	            ""Terminal"":""Internet"",
	            ""Appname"":""mbs"",
	            ""Iban"":""IR123456789012345678901234"",
	            ""Language"":""1""}");
            DispatcherMessage.EndPointModel = new EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<ActionResult xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns=""http://gateway.fanap.co.ir/"">
<IsSuccess>true</IsSuccess>
<ResultData xsi:type=""xsd:string"">فهيمه محبي</ResultData>
<Message>عملیات با موفقیت انجام شد#The operation finished successfuly.</Message>
<SeqNumber>1269</SeqNumber>
<RefrenceNumber>1213902</RefrenceNumber>
<TransDate>2021/01/28 10:07:50</TransDate>
<Result>Success</Result>
</ActionResult>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RecieverName : فهيمه", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_FaliedResponse()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	            ""MerchantCode"":1024,
	            ""TerminalCode"":1,
	            ""CardNumber"":""5022291087549612"",
	            ""ClientIP"":""127.0.0.1"",
	            ""Email"":""m@t.com"",
	            ""Terminal"":""Internet"",
	            ""Appname"":""mbs"",
	            ""Iban"":""IR123456789012345678901234"",
	            ""Language"":""1""}");
            DispatcherMessage.EndPointModel = new EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<ActionResult xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns=""http://gateway.fanap.co.ir/"">
                            <IsSuccess>false</IsSuccess>
                            <ResultData xsi:type=""xsd:string"">مائده شکوهی مجد</ResultData>
                            <Message>The number of transactions are more than maximum allowed.</Message>
                            <SeqNumber>1270</SeqNumber>
                            <RefrenceNumber>1213903</RefrenceNumber>
                            <TransDate>2020/12/28 09:24:49</TransDate>
                            <Result>RestrictedWithdrawalNo</Result>
                            </ActionResult>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 


        }

        [Fact]
        public async Task Mediator_InvalidaData_ThrowMediatorException1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	            ""MerchantCode"":1024,
	            ""TerminalCode"":1,
	            ""CardNumber"":"""",
	            ""ClientIP"":""127.0.0.1"",
	            ""Email"":""m@t.com"",
	            ""Terminal"":""Internet"",
	            ""Appname"":""mbs"",
	            ""Iban"":""IR123456789012345678901234"",
	            ""Language"":""1""}");

          await  Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }); 

        }


    }
}
