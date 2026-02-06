using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.LoadLegalCustomerAllRelations.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.In.Core.LoadLegalCustomerAllRelations
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.LoadLegalCustomerAllRelations.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.LoadLegalCustomerAllRelations.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenDataIsInValid_RerurnUnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1673, result.RsCode);
            }
            #region
            private string GenerateSuccessCoreResponse()
            {
                return @"<com.fanap.business.customer.valueobjects.SearchEsbRelationVO>
  <message>عملیات با موفقیت انجام شد.</message>
  <name>سفارت سوئد</name>
  <nationalCode>328077903263</nationalCode>
  <customerNumber>10047</customerNumber>
  <esbCustomerRelationVOS>
    <com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
      <endDate>1398/11/11</endDate>
      <removeDate>1400/11/03</removeDate>
      <startDate>1397/11/11</startDate>
      <relatedCustomerNumber>10015</relatedCustomerNumber>
      <relatedCustomerLastName>جعفري</relatedCustomerLastName>
      <relatedCustomerFirstName>قاسم</relatedCustomerFirstName>
      <relatedCustomerNationalCode>5839878995</relatedCustomerNationalCode>
      <statusId>18288837532</statusId>
      <statusValue>Ø­Ø°Ù�</statusValue>
      <relationTypeId>18288836368</relationTypeId>
      <relationTypeValue>مدير عامل</relationTypeValue>
    </com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
    <com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
      <endDate>1398/11/11</endDate>
      <removeDate>1400/11/03</removeDate>
      <startDate>1397/11/11</startDate>
      <relatedCustomerNumber>10053</relatedCustomerNumber>
      <relatedCustomerLastName>خسرو</relatedCustomerLastName>
      <relatedCustomerFirstName>آسيه</relatedCustomerFirstName>
      <relatedCustomerNationalCode>6179517371</relatedCustomerNationalCode>
      <statusId>18288837532</statusId>
      <statusValue>Ø­Ø°Ù�</statusValue>
      <relationTypeId>18288836369</relationTypeId>
      <relationTypeValue>عضو هيات مديره</relationTypeValue>
    </com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
    <com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
      <endDate>1400/01/11</endDate>
      <removeDate>1400/10/13</removeDate>
      <startDate>1399/01/11</startDate>
      <relatedCustomerNumber>10002</relatedCustomerNumber>
      <relatedCustomerLastName>لعيزلده</relatedCustomerLastName>
      <relatedCustomerFirstName>علي</relatedCustomerFirstName>
      <relatedCustomerNationalCode>120637947</relatedCustomerNationalCode>
      <statusId>18288837532</statusId>
      <statusValue>Ø­Ø°Ù�</statusValue>
      <relationTypeId>18288836368</relationTypeId>
      <relationTypeValue>مدير عامل</relationTypeValue>
    </com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
    <com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
      <endDate>1400/12/16</endDate>
      <removeDate>1400/10/13</removeDate>
      <startDate>1399/03/02</startDate>
      <relatedCustomerNumber>10004</relatedCustomerNumber>
      <relatedCustomerLastName>وتکلو</relatedCustomerLastName>
      <relatedCustomerFirstName>نورمحمد</relatedCustomerFirstName>
      <statusId>18288837530</statusId>
      <statusValue>Ù�Ø¹Ø§Ù„</statusValue>
      <relationTypeId>18288836370</relationTypeId>
      <relationTypeValue>رئيس هيات مديره</relationTypeValue>
    </com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
    <com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
      <endDate>1401/11/13</endDate>
      <startDate>1400/11/13</startDate>
      <relatedCustomerNumber>10032</relatedCustomerNumber>
      <relatedCustomerLastName>صادراتي</relatedCustomerLastName>
      <relatedCustomerFirstName>ارزي</relatedCustomerFirstName>
      <relatedCustomerNationalCode>9514774159</relatedCustomerNationalCode>
      <statusId>18288837530</statusId>
      <statusValue>Ù�Ø¹Ø§Ù„</statusValue>
      <relationTypeId>18288836369</relationTypeId>
      <relationTypeValue>عضو هيات مديره</relationTypeValue>
    </com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
    <com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
      <endDate>1405/11/03</endDate>
      <removeDate>1400/11/13</removeDate>
      <startDate>1400/10/03</startDate>
      <relatedCustomerNumber>10032</relatedCustomerNumber>
      <relatedCustomerLastName>صادراتي</relatedCustomerLastName>
      <relatedCustomerFirstName>ارزي</relatedCustomerFirstName>
      <relatedCustomerNationalCode>9514774159</relatedCustomerNationalCode>
      <statusId>18288837532</statusId>
      <statusValue>Ø­Ø°Ù�</statusValue>
      <relationTypeId>18288836368</relationTypeId>
      <relationTypeValue>مدير عامل</relationTypeValue>
    </com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
    <com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
      <endDate>1401/11/03</endDate>
      <startDate>1400/08/03</startDate>
      <relatedCustomerNumber>10053</relatedCustomerNumber>
      <relatedCustomerLastName>خسرو</relatedCustomerLastName>
      <relatedCustomerFirstName>آسيه</relatedCustomerFirstName>
      <relatedCustomerNationalCode>6179517371</relatedCustomerNationalCode>
      <statusId>18288837530</statusId>
      <statusValue>Ù�Ø¹Ø§Ù„</statusValue>
      <relationTypeId>18288836369</relationTypeId>
      <relationTypeValue>عضو هيات مديره</relationTypeValue>
    </com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
    <com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
      <removeDate>1400/11/03</removeDate>
      <sharePercent>20</sharePercent>
      <votingRights>20</votingRights>
      <relatedCustomerNumber>10008</relatedCustomerNumber>
      <relatedCustomerLastName>hmmmh</relatedCustomerLastName>
      <relatedCustomerFirstName>سامان</relatedCustomerFirstName>
      <relatedCustomerNationalCode>0085263970</relatedCustomerNationalCode>
      <statusId>18288837532</statusId>
      <statusValue>Ø­Ø°Ù�</statusValue>
      <relationTypeId>18288836371</relationTypeId>
      <relationTypeValue>سهامدار</relationTypeValue>
    </com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO>
  </esbCustomerRelationVOS>
  <rsCode>CU_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>3136</responseTimeMillis>
  <requestDateTime>1401/01/14-13:49.26.430</requestDateTime>
  <responseDateTime>1401/01/14-13:49.29.566</responseDateTime>
</com.fanap.business.customer.valueobjects.SearchEsbRelationVO>";
            }
            private string GenerateUnSuccessCoreResponse()
            {
                return @"<com.fanap.business.customer.valueobjects.SearchEsbRelationVO>
  <message>عملیات دارای خطا میباشد.</message>
  <rsCode>CU_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage> با کد ملی:14009802875مشتری فعالی یافت نشد.</errorMessage>
  <responseTimeMillis>17253</responseTimeMillis>
  <requestDateTime>1401/01/14-13:32.59.273</requestDateTime>
  <responseDateTime>1401/01/14-13:33.16.526</responseDateTime>
</com.fanap.business.customer.valueobjects.SearchEsbRelationVO>";
            }
            #endregion
        }
    }
}
