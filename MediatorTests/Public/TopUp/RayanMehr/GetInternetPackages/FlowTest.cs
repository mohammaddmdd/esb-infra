using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.TopUp.RayanMehr.GetInternetPackages
{
    public class FlowTest : MediatorInitializer<Mediator.RayanMehrGetInternetPackages.Mediator>
    {

        [Fact]
        public async Task Mediator_SuccessFull()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <s:Body>
                                          <GetInternetPackagesResponse xmlns=""http://tempuri.org/"">
                                                 <GetInternetPackagesResult xmlns:a=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                        <a:Boltons>
                                                               <a:BoltonV7>
                                                                      <a:DurationInHours>168</a:DurationInHours>
                                                                      <a:Id>54</a:Id>
                                                                      <a:IsActive>false</a:IsActive>
                                                                      <a:IsObsolete>true</a:IsObsolete>
                                                                      <a:Name>بسته اینترنت اعتباری - هفتگی - 2گیگ+4گیگ شبانه(2-8صبح)</a:Name>
                                                                      <a:Price>109000</a:Price>
                                                                      <a:OperatorId>1</a:OperatorId>
                                                                      <a:SymTypeId>1</a:SymTypeId>
                                                                  </a:BoltonV7>
                                                               <a:BoltonV7>
                                                                      <a:DurationInHours>720</a:DurationInHours>
                                                                      <a:Id>1862</a:Id>
                                                                      <a:IsActive>true</a:IsActive>
                                                                      <a:IsObsolete>false</a:IsObsolete>
                                                                      <a:Name>بسته دائمی-دکا تک 3گیگ+ 3گیگ+ 10000پیامک ودقیقه تماس داخل شبکه-130پیامک ودقیقه تماس بیرون شبکه</a:Name>
                                                                      <a:Price>300000</a:Price>
                                                                      <a:OperatorId>4</a:OperatorId>
                                                                      <a:SymTypeId>9</a:SymTypeId>
                                                                  </a:BoltonV7>
                                                           </a:Boltons>
                                                    </GetInternetPackagesResult>
                                             </GetInternetPackagesResponse>
                                      </s:Body>
                               </s:Envelope>
                            ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


    }
}
