using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.SabteAhval.InquiryPersonByNidBirthDate
{
   public class FlowTest : MediatorInitializer<Mediator.SabteAhval.InquiryPersonByNidBirthDate.Mediator>
    {
        [Fact]
        public async Task Mediator_newModelWithException_success()
        {
            DispatcherMessage.EndPointResponse = @"<?xml version='1.0' encoding='UTF-8'?>
<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
<S:Body>
<ns0:getEstelam4Response xmlns:ns0=""http://est"">
<return>
<birthDate>13500631</birthDate>
<bookNo>0</bookNo>
<bookRow>0</bookRow>
<deathStatus>0</deathStatus>
<family>2K7YqNmK2LHZig==</family>
<fatherName>2LHYrdmK2YU=</fatherName>
<gender>0</gender>
<message>IS_EXCEPTED</message>
<name>2YTYp9iv2YY=</name>
<nin>1451062877</nin>
<officeCode>108</officeCode>
<officeName>2KfYsdiv2KjZitmEIC0g2KfYsdiv2KjZitmE</officeName>
<shenasnameNo>0</shenasnameNo>
<shenasnameSeri>MTA=</shenasnameSeri>
<shenasnameSerial>885720</shenasnameSerial>
<deathDate></deathDate>
<exceptionMessage>{""exceptions"" :{""issue"":{""oldPersonNin"":"" 1465707557"",""shenasnameNo"":""176"",""code"":""22"",""message"":""Sanad_Is_Issue""}}}</exceptionMessage>
<zipcode>1396913354</zipcode>
<zipcode_Desc>چنانچه متقاضی فاقد کدپستی می باشد و یا کدپستی ایشان تغییر یافته است لازم است جهت به روز رسانی نشانی خود به آدرس www.sabteahval.ir مراجعه نمایند. </zipcode_Desc>
</return>
</ns0:getEstelam4Response>
</S:Body>
</S:Envelope>";

           await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
            Assert.Contains("Exceptions :{ issue", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
        }

        [Fact]
        public async Task MEdiator_SuccessModelWithoutException_Success()
        {
            DispatcherMessage.EndPointResponse = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
    <S:Body>
        <ns0:getEstelam4Response xmlns:ns0=""http://est"">
            <return>
                <birthDate>13580928</birthDate>
                <bookNo>0</bookNo>
                <bookRow>0</bookRow>
                <deathStatus>0</deathStatus>
                <family>2YjYrNiv2KfZhtmK</family>
                <fatherName>2LnZhNmK2LHYttin</fatherName>
                <gender>1</gender>
                <message></message>
                <name>2LnZitiz2Yo=</name>
                <nin>64418340</nin>
                <officeCode>328</officeCode>
                <officeName>2KrZh9ix2KfZhiAtINiq2YfYsdin2YY=</officeName>
                <shenasnameNo>9367</shenasnameNo>
                <shenasnameSeri>2KcxMw==</shenasnameSeri>
                <shenasnameSerial>783665</shenasnameSerial>
                <deathDate></deathDate>
                <exceptionMessage></exceptionMessage>
                <zipcode>1671615618</zipcode>
                <zipcode_Desc>چنانچه متقاضی فاقد کدپستی می باشد و یا کدپستی ایشان تغییر یافته است لازم است جهت به روز رسانی نشانی خود به آدرس www.sabteahval.ir مراجعه نمایند. </zipcode_Desc>
            </return>
        </ns0:getEstelam4Response>
    </S:Body>
</S:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("Exceptions :", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
    }
}
