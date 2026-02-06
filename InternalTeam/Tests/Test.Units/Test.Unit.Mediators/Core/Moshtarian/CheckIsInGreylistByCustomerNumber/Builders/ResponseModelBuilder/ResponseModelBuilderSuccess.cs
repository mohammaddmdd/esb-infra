using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Moshtarian.CheckIsInGreylistByCustomerNumber.Builders.ResponseModels
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }


        #region PrivateMethods

        private string BuildValidModel()
        {
                     
          return $@"<com.fanap.business.customer.valueobjects.CustomerBlacklistVO>
              <blacklistVO>
              <customerNumber>{RandomGenerator.IntegerMaker.Get()}</customerNumber>
              <firstName>{RandomGenerator.StringMaker.Get()}</firstName>
              <lastName>{RandomGenerator.StringMaker.Get()}</lastName>
              <certificateNumber>{RandomGenerator.IntegerMaker.Get()}</certificateNumber>
              <fatherName>{RandomGenerator.StringMaker.Get()}</fatherName>
              <birthDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</birthDate>
              <nationality>{RandomGenerator.StringMaker.Get()}</nationality>
              <mails>
                <com.fanap.service.customer.serviceobjects.MailSharedVO>
                  <id>{RandomGenerator.IntegerMaker.Get()}</id>
                  <mailDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</mailDate>
                  <number>{RandomGenerator.StringMaker.GetNumeric(5)}</number>
                </com.fanap.service.customer.serviceobjects.MailSharedVO>
              </mails>
              <birthLocation>{RandomGenerator.StringMaker.Get()}</birthLocation>
              <guiltType>
                <com.fanap.service.shared.serviceobjects.CategoryElementVO>
                  <value>{RandomGenerator.StringMaker.Get()}</value>
                </com.fanap.service.shared.serviceobjects.CategoryElementVO>
                <com.fanap.service.shared.serviceobjects.CategoryElementVO>
                  <value>{RandomGenerator.StringMaker.Get()}</value>
                </com.fanap.service.shared.serviceobjects.CategoryElementVO>
                <com.fanap.service.shared.serviceobjects.CategoryElementVO>
                  <value>{RandomGenerator.StringMaker.Get()}</value>
                </com.fanap.service.shared.serviceobjects.CategoryElementVO>
                <com.fanap.service.shared.serviceobjects.CategoryElementVO>
                  <value>{RandomGenerator.StringMaker.Get()}</value>
                </com.fanap.service.shared.serviceobjects.CategoryElementVO>
              </guiltType>
             <rsCode>-1</rsCode>
                <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                <otherValues/>
                <errorMessage></errorMessage>
                <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                <requestId></requestId>
              </blacklistVO>
              <rsCode>CU_01</rsCode>
              <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
              <otherValues/>
              <errorMessage></errorMessage>
              <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
              <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
              <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
            </com.fanap.business.customer.valueobjects.CustomerBlacklistVO>" ;
        }

        #endregion
    }
}
