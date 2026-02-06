using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.GetRequestDeposit
{
    public class FlowTest : MediatorInitializer<Mediator.Hamyari.GetRequestDeposit.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""SerialNumber"":""2007 / 25469""}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>(); 
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.EndPointResponse = @"{""customers"":[{""name"":""یوزر خفن"",""number"":""1""},
                    {""name"":""یوزر خفن"",""number"":""2957311""}],""noeHesab"":{""status"":1,""name"":""تستی 2"",""code"":""2222""},
                    ""sepordehJadid"":""223.8000.2595.1"",""amount"":""1000"",""hesabeBardashteMablagheEftetah"":""1.1.9.8"",""state"":6,
                    ""createTime"":""1399/04/12 - 21:45:15"",""stateTime"":""1399/05/04 - 16:28:37"",""comment"":"""",
                    ""agentBranchCode"":""2"",""serialNumber"":""2007/25469"",""creatorPanelType"":""EsbPanel"",
                    ""approverSupervisor"":{""status"":0,""name"":""ناظر اصلی"",""code"":""1""},
                    ""project"":{""status"":0,""name"":""بهمن آمد"",""code"":""2222""},
                    ""banker"":{""status"":0,""name"":""نعمت اله کلانتري"",""code"":""300""},
                    ""creatorKanon"":{""status"":1,""name"":""عباس لایقی"",""code"":""300""},
                    ""creatorHamyar"":{""status"":1,""name"":""راهنمای مهاجرتی - عباس لایقی"",
                    ""code"":""300""},""referenceKanon"":{""status"":1,""name"":""همیار1"",""code"":""55""},
                    ""referenceHamyar"":{""status"":1,""name"":""عماد"",""code"":""55""},""requestVersion"":309903}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));


        }
        [Fact]
        public async Task Mediator_InvalidData_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""SerialNumber"":""200/2546""}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            DispatcherMessage.EndPointResponse = @"{""ErrorCode"":0,""Message"":""درخواست مورد نظر وجود ندارد، یا شما به آن دسترسی ندارید""}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_InvalidData_ExceptionThrown()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""SerialNumber"":""200/2546""}");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.EndPointResponse = @"{""ErrorCode"":0,""Message"":""درخواست مورد نظر وجود ندارد، یا شما به آن دسترسی ندارید""}";


            await Assert.ThrowsAsync<MediatorException>(async () => {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService); }); 
        }


    }
}
