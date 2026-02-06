using Mediator.In.Cms.GetClosedCardAccounts.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetClosedCardAccounts
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Cms.GetClosedCardAccounts.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Cms.GetClosedCardAccounts.Mediator>
        {

            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCmsResponse();

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenToDateIsLessThanFromDate_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCmsResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);


                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessCmsResponse()
            {
                return @" <com.fanap.ccms.valueobjects.service.response.cardaccount.GetClosedCardAccountsResponseVO>
  <rsCode>Success</rsCode>
  <inputData>General</inputData>
  <message>عمليات با موفقيت انجام شد</message>
  <coreRSCode></coreRSCode>
  <cardAccountsList>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>1648</fileNumber>
      <customerNumber>64</customerNumber>
      <cardPAN>5022296500003220</cardPAN>
      <changeStateDate>1400/08/06</changeStateDate>
      <creationDate>1400/08/06</creationDate>
      <cardAccountGroupCode>11</cardAccountGroupCode>
      <creditLimit>5.0E7</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>123711733</fileNumber>
      <customerNumber>237117</customerNumber>
      <cardPAN>5022295100002285</cardPAN>
      <changeStateDate>1400/07/17</changeStateDate>
      <creationDate>1400/07/17</creationDate>
      <cardAccountGroupCode>265948010</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11053120</fileNumber>
      <customerNumber>10531</customerNumber>
      <cardPAN>5022295100002814</cardPAN>
      <changeStateDate>1400/07/22</changeStateDate>
      <creationDate>1400/07/22</creationDate>
      <cardAccountGroupCode>265948010</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11053118</fileNumber>
      <customerNumber>10531</customerNumber>
      <cardPAN>5022296500005084</cardPAN>
      <changeStateDate>1400/08/08</changeStateDate>
      <creationDate>1400/08/08</creationDate>
      <cardAccountGroupCode>265948018</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11500255</fileNumber>
      <customerNumber>15002</customerNumber>
      <cardPAN>5022295100002723</cardPAN>
      <changeStateDate>1400/08/11</changeStateDate>
      <creationDate>1400/08/11</creationDate>
      <cardAccountGroupCode>265948010</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>1110449</fileNumber>
      <customerNumber>11044</customerNumber>
      <cardPAN></cardPAN>
      <changeStateDate>1400/07/29</changeStateDate>
      <creationDate>1400/07/29</creationDate>
      <cardAccountGroupCode>265948042</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>123711761</fileNumber>
      <customerNumber>237117</customerNumber>
      <cardPAN>5022296500005126</cardPAN>
      <changeStateDate>1400/07/22</changeStateDate>
      <creationDate>1400/07/22</creationDate>
      <cardAccountGroupCode>265948031</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11500260</fileNumber>
      <customerNumber>15002</customerNumber>
      <cardPAN>5022296500004442</cardPAN>
      <changeStateDate>1400/07/16</changeStateDate>
      <creationDate>1400/07/16</creationDate>
      <cardAccountGroupCode>265948037</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11500254</fileNumber>
      <customerNumber>15002</customerNumber>
      <cardPAN>5022295100002715</cardPAN>
      <changeStateDate>1400/08/11</changeStateDate>
      <creationDate>1400/07/04</creationDate>
      <cardAccountGroupCode>265948010</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>123711757</fileNumber>
      <customerNumber>237117</customerNumber>
      <cardPAN>5022296500005159</cardPAN>
      <changeStateDate>1400/07/14</changeStateDate>
      <creationDate>1400/07/14</creationDate>
      <cardAccountGroupCode>265948030</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>13315426</fileNumber>
      <customerNumber>33154</customerNumber>
      <cardPAN>5022296500006173</cardPAN>
      <changeStateDate>1400/08/12</changeStateDate>
      <creationDate>1400/08/12</creationDate>
      <cardAccountGroupCode>265948044</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>123711776</fileNumber>
      <customerNumber>237117</customerNumber>
      <cardPAN></cardPAN>
      <changeStateDate>1400/07/11</changeStateDate>
      <creationDate>1400/07/10</creationDate>
      <cardAccountGroupCode>265948018</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>123711784</fileNumber>
      <customerNumber>237117</customerNumber>
      <cardPAN>5022295100002848</cardPAN>
      <changeStateDate>1400/08/04</changeStateDate>
      <creationDate>1400/08/04</creationDate>
      <cardAccountGroupCode>265947997</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11055644</fileNumber>
      <customerNumber>10556</customerNumber>
      <cardPAN>5022296600002635</cardPAN>
      <changeStateDate>1400/08/04</changeStateDate>
      <creationDate>1400/08/04</creationDate>
      <cardAccountGroupCode>265948046</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11138260</fileNumber>
      <customerNumber>11382</customerNumber>
      <cardPAN>5022296500005779</cardPAN>
      <changeStateDate>1400/07/17</changeStateDate>
      <creationDate>1400/07/17</creationDate>
      <cardAccountGroupCode>265948041</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11500266</fileNumber>
      <customerNumber>15002</customerNumber>
      <cardPAN>5022296500005795</cardPAN>
      <changeStateDate>1400/07/17</changeStateDate>
      <creationDate>1400/07/17</creationDate>
      <cardAccountGroupCode>265948041</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>110059149</fileNumber>
      <customerNumber>10059</customerNumber>
      <cardPAN>5022296600001421</cardPAN>
      <changeStateDate>1400/07/26</changeStateDate>
      <creationDate>1400/07/26</creationDate>
      <cardAccountGroupCode>54</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>123711780</fileNumber>
      <customerNumber>237117</customerNumber>
      <cardPAN>5022296500005712</cardPAN>
      <changeStateDate>1400/07/27</changeStateDate>
      <creationDate>1400/07/27</creationDate>
      <cardAccountGroupCode>265948018</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11055645</fileNumber>
      <customerNumber>10556</customerNumber>
      <cardPAN></cardPAN>
      <changeStateDate>1400/08/08</changeStateDate>
      <creationDate>1400/08/08</creationDate>
      <cardAccountGroupCode>1369</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>123711783</fileNumber>
      <customerNumber>237117</customerNumber>
      <cardPAN></cardPAN>
      <changeStateDate>1400/07/28</changeStateDate>
      <creationDate>1400/07/28</creationDate>
      <cardAccountGroupCode>265948018</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11104420</fileNumber>
      <customerNumber>11044</customerNumber>
      <cardPAN>5022296600002627</cardPAN>
      <changeStateDate>1400/08/04</changeStateDate>
      <creationDate>1400/08/04</creationDate>
      <cardAccountGroupCode>265948046</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>13315422</fileNumber>
      <customerNumber>33154</customerNumber>
      <cardPAN>5022296500005977</cardPAN>
      <changeStateDate>1400/08/08</changeStateDate>
      <creationDate>1400/08/08</creationDate>
      <cardAccountGroupCode>265948044</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>123711777</fileNumber>
      <customerNumber>237117</customerNumber>
      <cardPAN>5022296633338742</cardPAN>
      <changeStateDate>1400/07/11</changeStateDate>
      <creationDate>1400/07/11</creationDate>
      <cardAccountGroupCode>265948018</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>16822</fileNumber>
      <customerNumber>68</customerNumber>
      <cardPAN>5022296600002643</cardPAN>
      <changeStateDate>1400/08/04</changeStateDate>
      <creationDate>1400/08/04</creationDate>
      <cardAccountGroupCode>265948046</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>123711787</fileNumber>
      <customerNumber>237117</customerNumber>
      <cardPAN>5022296500005985</cardPAN>
      <changeStateDate>1400/08/10</changeStateDate>
      <creationDate>1400/09/15</creationDate>
      <cardAccountGroupCode>265948018</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11138267</fileNumber>
      <customerNumber>11382</customerNumber>
      <cardPAN>5022296500006033</cardPAN>
      <changeStateDate>1400/08/10</changeStateDate>
      <creationDate>1400/08/10</creationDate>
      <cardAccountGroupCode>265948044</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>14777714</fileNumber>
      <customerNumber>47777</customerNumber>
      <cardPAN>5022296500006231</cardPAN>
      <changeStateDate>1400/08/12</changeStateDate>
      <creationDate>1400/08/12</creationDate>
      <cardAccountGroupCode>265948044</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11500265</fileNumber>
      <customerNumber>15002</customerNumber>
      <cardPAN>5022296500005787</cardPAN>
      <changeStateDate>1400/07/17</changeStateDate>
      <creationDate>1400/07/17</creationDate>
      <cardAccountGroupCode>265948041</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>123711781</fileNumber>
      <customerNumber>237117</customerNumber>
      <cardPAN>5022296500005720</cardPAN>
      <changeStateDate>1400/07/27</changeStateDate>
      <creationDate>1400/07/27</creationDate>
      <cardAccountGroupCode>265948018</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>123711782</fileNumber>
      <customerNumber>237117</customerNumber>
      <cardPAN></cardPAN>
      <changeStateDate>1400/07/28</changeStateDate>
      <creationDate>1400/07/28</creationDate>
      <cardAccountGroupCode>440</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11055648</fileNumber>
      <customerNumber>10556</customerNumber>
      <cardPAN>5022297300000853</cardPAN>
      <changeStateDate>1400/08/10</changeStateDate>
      <creationDate>1400/08/10</creationDate>
      <cardAccountGroupCode>33</cardAccountGroupCode>
      <creditLimit>5000000.0</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>123711778</fileNumber>
      <customerNumber>237117</customerNumber>
      <cardPAN>5022293333338741</cardPAN>
      <changeStateDate>1400/07/12</changeStateDate>
      <creationDate>1400/07/12</creationDate>
      <cardAccountGroupCode>265948018</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11055647</fileNumber>
      <customerNumber>10556</customerNumber>
      <cardPAN></cardPAN>
      <changeStateDate>1400/08/08</changeStateDate>
      <creationDate>1400/08/08</creationDate>
      <cardAccountGroupCode>1369</cardAccountGroupCode>
      <creditLimit>5.0E7</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11055650</fileNumber>
      <customerNumber>10556</customerNumber>
      <cardPAN>5022296600002817</cardPAN>
      <changeStateDate>1400/08/10</changeStateDate>
      <creationDate>1400/08/10</creationDate>
      <cardAccountGroupCode>265948046</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11138274</fileNumber>
      <customerNumber>11382</customerNumber>
      <cardPAN>5022296500006165</cardPAN>
      <changeStateDate>1400/08/12</changeStateDate>
      <creationDate>1400/08/12</creationDate>
      <cardAccountGroupCode>265948044</cardAccountGroupCode>
      <creditLimit>5.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11104417</fileNumber>
      <customerNumber>11044</customerNumber>
      <cardPAN>5022296600002619</cardPAN>
      <changeStateDate>1400/07/24</changeStateDate>
      <creationDate>1400/07/24</creationDate>
      <cardAccountGroupCode>54</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
    <com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
      <fileNumber>11055646</fileNumber>
      <customerNumber>10556</customerNumber>
      <cardPAN></cardPAN>
      <changeStateDate>1400/08/08</changeStateDate>
      <creationDate>1400/08/08</creationDate>
      <cardAccountGroupCode>1369</cardAccountGroupCode>
      <creditLimit>1.0E8</creditLimit>
    </com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO>
  </cardAccountsList>
</com.fanap.ccms.valueobjects.service.response.cardaccount.GetClosedCardAccountsResponseVO>";
            }
            private string GenerateUnSuccessCmsResponse()
            {
                return @"<com.fanap.ccms.valueobjects.service.response.cardaccount.GetClosedCardAccountsResponseVO>
                          <rsCode>BusinessException</rsCode>
                          <inputData>Date</inputData>
                          <message>تاریخ شروع تغییر وضعیت نباید از تاریخ پایان تغییر وضعیت بزرگتر باشد</message>
                          <coreRSCode></coreRSCode>
                        </com.fanap.ccms.valueobjects.service.response.cardaccount.GetClosedCardAccountsResponseVO>";
            }
            #endregion
        }
    }
}
