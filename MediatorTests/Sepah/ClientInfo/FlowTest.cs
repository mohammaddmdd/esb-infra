using System.Text;
using UnitTest.Infrastructure;
using Xunit;


namespace MediatorTests
{
    public class FlowTest : MediatorInitializer<Mediator.ClientInfo.InquiryPayaSatna.Mediator>
    {


        //  سه بخش شامل : 
        // اول نام متد 
        // دوم عملیات مربوط 
        // بخش  سوم نتیجه تست می باشد. 

        [Fact]
        public void InquiryPayaSatna_ClientsInfoChecking_UnsuccessTran()
        {         

            //arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:ws='http://ws/'>
                                                   <soapenv:Header/>
                                                   <soapenv:Body>
                                                      <ws:inquiryPayaSatna>
                                                         <!--Optional:-->
                                                            <clientInfo>
                                                            <gateIndex>7889</gateIndex>
                                                            <!--Optional:-->
                                                            <gateType>INTRANET</gateType>
                                                            <sequence>12345678</sequence>
                                                            <!--Optional:-->
                                                            <userCredentials>
                                                               <!--Optional:-->
                                                               <userName></userName>
                                                               <!--Optional:-->
                                                               <userPassword></userPassword>
                                                            </userCredentials>
                                                         </clientInfo>
                                                      </ws:inquiryPayaSatna>
                                                   </soapenv:Body>
                                                </soapenv:Envelope>");

            //act
            Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService).ConfigureAwait(false);

            // assert 
            Assert.Contains("<errorCode>12012</errorCode>", DispatcherMessage.EndPointResponse);
        }

        [Fact]
        public void InquirypayaSatna_ClientinfoCheck_SuccessTran()
        {
            // arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:ws='http://ws/'>
                                                   <soapenv:Header/>
                                                   <soapenv:Body>
                                                      <ws:inquiryPayaSatna>
                                                         <!--Optional:-->
                                                            <clientInfo>
                                                            <gateIndex>7889</gateIndex>
                                                            <!--Optional:-->
                                                            <gateType>INTRANET</gateType>
                                                            <sequence>12345678</sequence>
                                                            <!--Optional:-->
                                                            <userCredentials>
                                                               <!--Optional:-->
                                                               <userName>dotin980724</userName>
                                                               <!--Optional:-->
                                                               <userPassword>dotin980724</userPassword>
                                                            </userCredentials>
                                                         </clientInfo>
                                                      </ws:inquiryPayaSatna>
                                                   </soapenv:Body>
                                                </soapenv:Envelope>");


            Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService).ConfigureAwait(false);


            DispatcherMessage.EndPointResponse = @"<S:Envelope xmlns:S='http://schemas.xmlsoap.org/soap/envelope/'>
                                                   <S:Header>
                                                         <WorkContext xmlns='http://oracle.com/weblogic/soap/workarea/'>rO0ABXoAAAHbABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAld2VibG9naWMuYXBwLlBheWFTYXRuYUhvc3RBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcwNzIxLjY4ACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3ACd3ZWJsb2dpYy5hcHAuVHJhbnNmZXJNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC40ODMAAA==</WorkContext>
                                                   </S:Header>
                                                   <S:Body>
                                                      <ns0:inquiryPayaSatnaResponse xmlns:ns0='http://ws.sepah.com/'>
                                                          <return>
                                                            <paya>ENABLE</paya>
                                                            <satna>ENABLE</satna>
                                                          </return>
                                                      </ns0:inquiryPayaSatnaResponse>
                                                   </S:Body>
                                                </S:Envelope>";
            //act

            Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService).ConfigureAwait(false);



            //assert
            Assert.Contains("inquiryPayaSatnaResponse", DispatcherMessage.EndPointResponse);
        }


        [Fact]
        public void InquiryPayaSatna_CilenInfoCheking_Success()
        {

            // arrange
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/' xmlns:ws='http://ws/'>
                                                   <soapenv:Header/>
                                                   <soapenv:Body>
                                                      <ws:inquiryPayaSatna>
                                                         <!--Optional:-->
                                                            <clientInfo>
                                                            <gateIndex>7889</gateIndex>
                                                            <!--Optional:-->
                                                            <gateType>INTRANET</gateType>
                                                            <sequence>12345678</sequence>
                                                            <!--Optional:-->
                                                            <userCredentials>
                                                               <!--Optional:-->
                                                               <userName>dotin980724</userName>
                                                               <!--Optional:-->
                                                               <userPassword>dotin980724</userPassword>
                                                            </userCredentials>
                                                         </clientInfo>
                                                      </ws:inquiryPayaSatna>
                                                   </soapenv:Body>
                                                </soapenv:Envelope>");

            //act 
            Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService).ConfigureAwait(false);

            //assert 
            Assert.Contains("inquiry-paya-satna", DispatcherMessage.X_Www_Form_Urlencoded_Content);
        }
    }
}
