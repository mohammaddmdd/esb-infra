using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Edgham.login.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Edgham.Ansar.login
{
    public class FlowTest
    {
        

        public class OutflowTest : MediatorInitializer<Mediator.In.Edgham.login.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessAnsarLoginResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenPasswordIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessAnsarLoginResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessAnsarLoginResponse()
            {
                return @"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
   <S:Body>
       <ns2:loginStaticResponse xmlns:ns2 = ""http://service.yaghut.modern.tosan.com/"">
           <return>
              <foreignName> استعلام تسهيلات کارکنان</foreignName>
                 <lastLoginTime> 2022-01-13T11:27:39.068 + 03:30 </lastLoginTime>
                           <name> استعلام تسهيلات کارکنان</name>
                              <sessionId> bd82c9d2-436b-42ff-b8e7-592497e41a75 </sessionId>
                                         <title> تسهيلات کارکنان </title>
                                         </return>
                                      </ns2:loginStaticResponse>
                                    </S:Body>
                                  </S:Envelope>";
            }

            private string GenerateUnSuccessAnsarLoginResponse()
            {
                return @"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Body>
                           <S:Fault xmlns:ns4 = ""http://www.w3.org/2003/05/soap-envelope"">
                               <faultcode> S:Server </faultcode>
                                  <faultstring> InvalidCredentialsWSException </faultstring>
                               </S:Fault>
                             </S:Body>
                           </S:Envelope>";
            }
            #endregion
        }
    }
}
