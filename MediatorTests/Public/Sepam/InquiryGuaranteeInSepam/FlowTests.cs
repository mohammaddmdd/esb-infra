using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sepam.InquiryGuaranteeInSepam
{
    public class FlowTests : MediatorInitializer<Mediator.Sepam.InquiryGuaranteeInSepam.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""GuaranteeCode"":""sdfsdf123456789l"",""NationalId"":""0123456789""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"">
   <soapenv:Body>
      <NS1:RESBLGSMSV1 xmlns:NS1=""http://isc.co.ir"">
         <NS1:TRACKNO>SEPAMSEPB13990626120045709683</NS1:TRACKNO>
         <NS1:LGNUMBER>0005498608400428</NS1:LGNUMBER>
         <NS1:NATIONALID>10780042000</NS1:NATIONALID>
         <NS1:LGInfo>ضمانت نامه در وضعیت صادر شده قرار دارد</NS1:LGInfo>
         <NS1:LGSTATUS>1</NS1:LGSTATUS>
         <NS1:ISDEPTOR>N</NS1:ISDEPTOR>
         <NS1:ISSUSPENDED>N</NS1:ISSUSPENDED>
         <NS1:RetCode>WBS001</NS1:RetCode>
         <NS1:OPRDesc>PROCESS OK</NS1:OPRDesc>
      </NS1:RESBLGSMSV1>
   </soapenv:Body>
</soapenv:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_NotAuthorized_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""GuaranteeCode"":""sdfsdf1234567890"",""NationalId"":""0023456789""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<?xml version=""1.0"" encoding=""utf-8""?>
                                            <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"">
                                            <soapenv:Body>
                                            <NS1:RESBLGSMSV1 xmlns:NS1=""http://isc.co.ir"">
                                            <NS1:RetCode>WBS021</NS1:RetCode>
                                            <NS1:OPRDesc>User is not Authorized</NS1:OPRDesc>
                                            </NS1:RESBLGSMSV1>
                                            </soapenv:Body>
                                            </soapenv:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1707", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_Expired_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""GuaranteeCode"":""sdfsdf1234567890"",""NationalId"":""0023456789""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"">
   <soapenv:Body>
      <NS1:RESBLGSMSV1 xmlns:NS1=""http://isc.co.ir"">
         <NS1:TRACKNO>SEPAMSEPB13990626093929509556</NS1:TRACKNO>
         <NS1:LGNUMBER>3401598641226405</NS1:LGNUMBER>
         <NS1:NATIONALID>14003570909</NS1:NATIONALID>
         <NS1:LGInfo>ضمانت نامه ابطال شده است.</NS1:LGInfo>
         <NS1:LGSTATUS>6</NS1:LGSTATUS>
         <NS1:ISDEPTOR>N</NS1:ISDEPTOR>
         <NS1:ISSUSPENDED>N</NS1:ISSUSPENDED>
         <NS1:RetCode>WBS001</NS1:RetCode>
         <NS1:OPRDesc>PROCESS OK</NS1:OPRDesc>
      </NS1:RESBLGSMSV1>
   </soapenv:Body>
</soapenv:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("GuaranteeInfo : ضمانت نامه ابطال شده است", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidaData_OutFlowException_Casting1016Error()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""GuaranteeCode"":""sdfsdf1234567890"",""NationalId"":""0023456789""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<?xml version=""1.0"" encoding=""utf-8""?>
                                            <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"">
                                            <soapenv:Body>
                                            <NS1:RESBLGSMSV1 xmlns:NS1=""http://isc.co.ir/"">
                                            <RetCode>WBS021</RetCode>
                                            <NS1:OPRDesc>User is not Authorized</NS1:OPRDesc>
                                            </NS1:RESBLGSMSV1>
                                            </soapenv:Body>
                                            </soapenv:Envelope>";

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
    }
}
