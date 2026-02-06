using Mediator.IPG.ThidPartyPayment;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Ipg.TransferCardToIban
{
    public class FlowTest : MediatorInitializer<Mediator.Ipg.TransferCardToIban.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	""merchantCode"":1024,
	""TerminalCode"":1,
	""CardNumber"":""5022291087549612"",
	""Pin2"":""12345"",
	""Cvv2"":""021"",
	""ExpireMonth"":""12"",
	""ExpireYear"":""03"",
	""Iban"":""IR190700001000117800133001"",
	""Amount"":""10"",
	""ReferenceNumber"":""1213903"",
	""Email"":""m@t.com"",
	""ClientIP"":""127.0.0.1"",
	""TransferFromDesc"":"""",
	""TransferToDesc"":"""",
	""Appname"":""mbs"",
	""TransactionId"":""C5163-E55b2d868607c4f078656d9bf1d4fd547-20201230183650994-3384"", 
	""Terminal"":""InternetBank""}");
            DispatcherMessage.EndPointModel= new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<?xml version=""1.0"" encoding=""utf-8""?>
<ActionResult xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns=""http://gateway.fanap.co.ir/"">
  <IsSuccess>true</IsSuccess>
  <Message>عملیات با موفقیت انجام شد#عمليات با موفقيت انجام شد</Message>
  <SeqNumber>1275</SeqNumber>
  <RefrenceNumber>877534515678</RefrenceNumber>
  <TransDate>2021/01/28 15:00:11</TransDate>
  <Result>Success</Result>
</ActionResult>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));


        }

        [Fact]
        public async Task Mediator_invalidData_throwException_1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	""merchantCode"":1024,
	""TerminalCode"":1,
	""CardNumber"":""5022291087549612"",
	""Pin2"":""12345"",
	""Cvv2"":""021"",
	""ExpireMonth"":""12"",
	""ExpireYear"":""03"",
	""Iban"":""IR190700001000117800133001"",
	""Amount"":""10"",
	""ReferenceNumber"":""1213903"",
	""Email"":""m@t.com"",
	""ClientIP"":""127.0.0.1"",
	""TransferFromDesc"":"""",
	""TransferToDesc"":"""",
	""Appname"":""mbs"",
	""TransactionId"":""C5163-E55b2d868607c4f078656d9bf1d4fd547-20201230183650994-3384"", 
	""Terminal"":""mytestTerminal""}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
             {

                 await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

             });

        }

        [Fact]
        public async Task Mediator_ValidData_unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
	""merchantCode"":1024,
	""TerminalCode"":1,
	""CardNumber"":""5022291087549612"",
	""Pin2"":""12345"",
	""Cvv2"":""021"",
	""ExpireMonth"":""12"",
	""ExpireYear"":""03"",
	""Iban"":""IR190700001000117800133001"",
	""Amount"":""10"",
	""ReferenceNumber"":""1213903"",
	""Email"":""m@t.com"",
	""ClientIP"":""127.0.0.1"",
	""TransferFromDesc"":"""",
	""TransferToDesc"":"""",
	""Appname"":""mbs"",
	""TransactionId"":""C5163-E55b2d868607c4f078656d9bf1d4fd547-20201230183650994-3384"", 
	""Terminal"":""InternetBank""}");
            DispatcherMessage.EndPointModel = new EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<ActionResult xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns=""http://gateway.fanap.co.ir/"">
<IsSuccess>false</IsSuccess>
<Message>The input pin2 is not correct.</Message>
<SeqNumber>1270</SeqNumber>
<RefrenceNumber>353065662162</RefrenceNumber>
<TransDate>2020/12/31 10:52:48</TransDate>
<Result>IncorrectPin</Result>
</ActionResult>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);



        }
    }
}
