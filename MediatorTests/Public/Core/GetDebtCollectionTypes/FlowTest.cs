using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetDebtCollectionTypes
{
    public class FlowTest : MediatorInitializer<Mediator.Core.GetDebtCollectionTypes.Mediator>
    {
        [Fact]
        public async Task MediatorWithCorrectRequest_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.service.debtcollection.serviceobjects.DCTypeDataListDTO>
                                                <dcTypeServiceDTOList>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>2223</code>
                                                    <title>تست ريحانه</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>565</code>
                                                    <title>(لطفا تغيير ندهيد) نوع تست الهام</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>242424</code>
                                                    <title>وصولي پر</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>1111</code>
                                                    <title>نوع تست ويرايش جريان</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>659</code>
                                                    <title>نوع وصول مطالباتي تستي</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>2424</code>
                                                    <title>وصول مطالبات ضمانت‌نامه پر</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>24325</code>
                                                    <title>تست</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>8978978</code>
                                                    <title>تست مائده</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>525</code>
                                                    <title>نوع تست سرويس</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>2345</code>
                                                    <title>نوع تستي عدم پرداخت چک</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>321321</code>
                                                    <title>نوع نازنين</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>333</code>
                                                    <title>نوع اموزش رفاه 2</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>44444</code>
                                                    <title>نوع آموزش رفاه</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>101</code>
                                                    <title>دموي گردشگري</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>1990</code>
                                                    <title>نوع هزينه‌دار شيما</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>20</code>
                                                    <title>نوع۲۰</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>987</code>
                                                    <title>دادحواست789</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>6061</code>
                                                    <title>دادخواست۶۰۶۰</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>123456</code>
                                                    <title>نوع1234565</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>9875</code>
                                                    <title>نوع SKB</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>41991</code>
                                                    <title>وصول مطالبات سطح سرپرستي پر</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>0012</code>
                                                    <title>تست رسالت</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>12345</code>
                                                    <title>نوع تست پيامکي</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>54321</code>
                                                    <title>نوع تست پيامکي جديد</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>6670</code>
                                                    <title>نوع وصول تمليک</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>1800</code>
                                                    <title>نوع تست</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>566</code>
                                                    <title>نوع تستي الهام(لطفا تغيير ندهيد)</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>1234</code>
                                                    <title>کپي نوع مدرکدار 2</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>34567</code>
                                                    <title>کپي نوع مدرک‌دار</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>567</code>
                                                    <title>نوع وصول با مدرک</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>2034</code>
                                                    <title>نوع کپي</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>1300</code>
                                                    <title>نوع تست مدارک</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>4567</code>
                                                    <title>نوع بقيه</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>0987</code>
                                                    <title>نوع رسالت</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>3546</code>
                                                    <title>نوع من</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>234</code>
                                                    <title>عنوان نوع وصول مطالبات:</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>77157715</code>
                                                    <title>تست فائزه</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>1123</code>
                                                    <title>نوع تست اولويت(تغيير ندهيد)</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>1</code>
                                                    <title>نوع پرونده وصول مطالباتي سطح شعبه</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>4</code>
                                                    <title>نوع وصول مطالبات سطح شعبه</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>6</code>
                                                    <title>نوع تستي حقوقي ( لطفا تغيير ندهيد)</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>8</code>
                                                    <title>نوع تست اخطار تعاون</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>789</code>
                                                    <title>نوع سندرهني</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>11</code>
                                                    <title>نوع تستسندرهني</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>9</code>
                                                    <title>نوع تست اخطار سپه</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>74125</code>
                                                    <title>نوع تستي شيما 5</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>6060</code>
                                                    <title>دادخواست تستي2</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>1308</code>
                                                    <title>وصول-فاطمه-صدور قرار تامين خواسته</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>1000</code>
                                                    <title>نوع-وصول-مطالبات-نازنين-حقوقي</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>422</code>
                                                    <title>نوع تستي شيما 2</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>010</code>
                                                    <title>010</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>411</code>
                                                    <title>نوع تستي حقوقي شيما</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>20666</code>
                                                    <title>نوعي تستي فاطمه براي اقدام حقوقي</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>5841</code>
                                                    <title>نوع کامل سارا</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>456</code>
                                                    <title>نوع تستي اخطار بدون اولويت</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>660</code>
                                                    <title>نوع وصول مطالبات تست 2</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>555</code>
                                                    <title>نوع مورچه</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>444</code>
                                                    <title>نوع تستي شيما</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>111</code>
                                                    <title>نوع تست شروع اقدام قانوني</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>23</code>
                                                    <title>بلب</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>987535</code>
                                                    <title>نوع تست اقدام قانوني با اولويت صفر</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>007</code>
                                                    <title>نوع سطح شعبه داراي تمامي اقدام قانوني‌ها تا کنون</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>7066</code>
                                                    <title>تست نيمه نهايي</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>147</code>
                                                    <title>نوع وصول مطالبات 2</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>7715</code>
                                                    <title>تست نهايي</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>123333</code>
                                                    <title>تست ثبت نوع وصول مطالبات جهت مورد اشکال مدارک</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>65842</code>
                                                    <title>تست سارا</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>3</code>
                                                    <title>نوع وصول مطالبات سطح حقوقي</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>2</code>
                                                    <title>نوع وصول مطالبات سطح سرپرستي</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                  <com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                    <code>100</code>
                                                    <title>امور مشتريان</title>
                                                  </com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO>
                                                </dcTypeServiceDTOList>
                                                <rsCode>DC_00</rsCode>
                                                <transactionCode>-1</transactionCode>
                                                <otherValues/>
                                                <errorMessage></errorMessage>
                                                <responseTimeMillis>8813</responseTimeMillis>
                                                <requestDateTime>1400/04/12-13:26.05.867</requestDateTime>
                                                <responseDateTime>1400/04/12-13:26.14.680</responseDateTime>
                                                </com.fanap.service.debtcollection.serviceobjects.DCTypeDataListDTO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task MediatorWithInCorrectRequest_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                      <rsCode>GE_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>کلمه کاربری یا رمز عبور اشتباه است.</errorMessage>
                                                      <responseTimeMillis>16</responseTimeMillis>
                                                      <requestDateTime>1400/04/12-13:39.36.764</requestDateTime>
                                                      <responseDateTime>1400/04/12-13:39.36.780</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('\"', ' '));
        }
    }
}
