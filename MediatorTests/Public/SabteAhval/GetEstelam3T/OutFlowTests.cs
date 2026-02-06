using FluentAssertions;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.SabteAhval.GetEstelam3T
{
    public class OutFlowTests : MediatorInitializer<Mediator.SabteAhval.GetEstelam3T.Mediator>
    {
        [Fact]
        public async Task With_Success_EndpointRespons_Esb_OutPut_Should_Be_Success()
        {
            DispatcherMessage.EndPointResponse = SetEndpointResponseWithSuccess();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse
                .Should().Contain(
                "\"IsSuccess\":true",
                "\"Exceptions\":\"\"");
        }

        [Fact]
        public async Task With_SuccessWithException_EndpointRespons_Esb_OutPut_Should_Be_Success_With_Exception_Data()
        {
            DispatcherMessage.EndPointResponse = SetEndPointResponsWithSuccessWithException();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse
                .Should().ContainAll(
                "\"RsCode\":2312",
                "\"IsSuccess\":true",
                "\"Exceptions\":{\"marked\"");
        }

        [Fact]
        public async Task When_Record_Not_Found_It_Should_Map_With_1122_Code_As_Succeed()
        {
            DispatcherMessage.EndPointResponse = SetEndPointResponseWithUnsuccess();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse
                .Should().ContainAll(
                    "\"RsCode\":1122",
                    "\"IsSuccess\":true",
                    "\"ConversationId\":\"NTVlNzhlZTktNWY3ZS00YmJmLWFhZmUtM2E3YTk2MmE5NGJm\"",
                    "\"Signature\":\"EBYLJHh4DUcdkBgn",
                    "\"Exceptions\":\"\"",
                    "\"ErrorList\":null");
        }
        
        #region private helper methods
        private string SetEndpointResponseWithSuccess()
        {
            return
                @"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                   <S:Body>
                      <ns0:getEstelam3TResponse xmlns:ns0=""http://est"">
                         <return>
                            <estelam3TPersonInfoResult>
                               <nin>2093580489</nin>
                               <name>2LnYp9ix2YHZhw==</name>
                               <family>2K7ZhNmK2YTZig==</family>
                               <fatherName>2YPZhdin2YQ=</fatherName>
                               <shenasnameSeri>2Kc3Nw==</shenasnameSeri>
                               <shenasnameNo>5348</shenasnameNo>
                               <shenasnameSerial>280111</shenasnameSerial>
                               <birthDate>13650604</birthDate>
                               <gender>0</gender>
                               <deathStatus>0</deathStatus>
                               <officeCode>813</officeCode>
                               <officeName>2LPYp9ix2YogLSDYs9in2LHZig==</officeName>
                               <bookNo>0</bookNo>
                               <bookRow>0</bookRow>
                               <message/>
                               <exceptionMessage/>
                               <deathDate/>
                            </estelam3TPersonInfoResult>
                            <trackingInfo>
                               <responseTime>2021-04-20 19:40:38.0</responseTime>
                               <conversationId>MTY4NjdlMWUtZDc4MC00ZGQ5LWFiNzEtNjMyYzY2NzEzNGJl</conversationId>
                               <signature>Uvb/PowImV9XIIj9DktYBRWRmnYJuWYi5BdQETh5OV49PcXNayaTpu9OksoZO6cu5ke9sQkmljNn384BZEB5pqO7LFzTc4k1jnuzfEISD9im4IhdKXnVNI5o5OOBjeprmMNR5OykJqBmFrRi4CkGj/ARA4bogUIF6QRTxX97h/TA+hk5yRPyVbzIbGRMd5GxtX0EflqhzCLEycsf2oQW/GKf/KPFRrs7IIJMbpqA89TnKMIa5l18Knz9BDYzxQAmJB9IL3050wC321jUF2xiMuRU1iR0gat73ORzDC6IFqhTIjkxt5qVkGron1e3HtArzxEmFwplNqkbmapB021UNQ==</signature>
                            </trackingInfo>
                            <serviceStatus>
                               <message>single.record</message>
                               <status>200</status>
                            </serviceStatus>
                         </return>
                      </ns0:getEstelam3TResponse>
                   </S:Body>
                </S:Envelope>";
        }

        private string SetEndPointResponsWithSuccessWithException()
        {
            return
                @"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                     <S:Body>
                     <ns0:getEstelam3TResponse xmlns:ns0=""http://est"">
                     <return>
                        <estelam3TPersonInfoResult>
                        <nin>0</nin>
                        <shenasnameNo>0</shenasnameNo>
                        <shenasnameSerial>0</shenasnameSerial>
                        <birthDate>0</birthDate>
                        <gender>0</gender>
                        <deathStatus>0</deathStatus>
                        <officeCode>0</officeCode>
                        <bookNo>0</bookNo>
                        <bookRow>0</bookRow>
                        <message>is.excepted</message>
                        <exceptionMessage>{""exceptions"" :{""marked"":{""code"":""422"",""message"":""Sanad_Is_Marked""}}}</exceptionMessage>
                        </estelam3TPersonInfoResult>
                        <trackingInfo>
                        <responseTime>2021-04-20 19:38:07.0</responseTime>
                        <conversationId>ZWNlNTg0MGMtZmZlMS00MzUwLWI2NjEtY2ViYzBlYjYyMmU2</conversationId>
                        <signature>GQMFP0ozcZLfG/4CECUqAdtGtqxixIks326lhgiNkMuaj1U6JQNgPcjFNB3MnOOKo06A4HN7zT+W1QKz6zGvGICLad4kT87LCctNX+H4khPbebyG8v9bphX88je7BTK1TUaAQ9py2/wc3eWjy6AmPgBt5vUE4eVNkgMN92K/4ENcfrt9cbnZ78AT9LCUwdaS8//3FpYZ0FnaYJjtg0jbtyxqdCqVNgdA6o4AwxlPoTKto2jhzDCDvyVqfzFdvtRSEvmrZiD+hBzNG7WLLL7hCeGb+KZdTogUDIxteuTkEHkf9qEUE9vAvimA/OdcW9F755qQDPiV4Q6TdjM0jGrFFQ==</signature>
                        </trackingInfo>
                        <serviceStatus>
                        <message>single.record</message>
                        <status>200</status>
                        </serviceStatus>
                    </return>
                    </ns0:getEstelam3TResponse>
                    </S:Body>
                    </S:Envelope>";

        }

        private string SetEndPointResponseWithUnsuccess()
        {
            return 
                @"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                   <S:Body>
                      <ns0:getEstelam3TResponse xmlns:ns0=""http://est"">
                         <return>
                            <trackingInfo>
                               <responseTime>2021-04-20 19:41:40.0</responseTime>
                               <conversationId>NTVlNzhlZTktNWY3ZS00YmJmLWFhZmUtM2E3YTk2MmE5NGJm</conversationId>
                               <signature>EBYLJHh4DUcdkBgnZkCW5TZF8bkO9ABbXBEJk6DF15cfwofLIMvXPLHOn9xYn2qnNehBd3I1BBFN+DBAQNabmv0uLgPC2BN0E3qBFSsH7q5K8OslHZYvjCuUp0HXM45ndJiipuAbqc/0v5za1tPlaONzBSl+HlkXv7dpH52HwwxKKspGstLeBnYoC6ovUiByzCh5OXHdYk3pWSeKgDIKDkAFbH68Wxtmy/efAziAxzZPNG+XcZZJYcZdf5Lb+HcPUallEX7yJXjexwNhykj9bvpmvPZG69F5AxxHSN68borLVDCWk2lBLu+M90CcbCi2LYriVT2wCtG1WgLl7yKprw==</signature>
                            </trackingInfo>
                            <serviceStatus>
                               <message>err.record.not.found</message>
                               <status>300</status>
                            </serviceStatus>
                         </return>
                      </ns0:getEstelam3TResponse>
                   </S:Body>
                </S:Envelope>";
        }
        #endregion
    }
}
