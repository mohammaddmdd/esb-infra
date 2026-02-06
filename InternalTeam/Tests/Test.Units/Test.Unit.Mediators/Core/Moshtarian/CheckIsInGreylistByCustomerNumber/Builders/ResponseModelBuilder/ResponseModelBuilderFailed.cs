using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Moshtarian.CheckIsInGreylistByCustomerNumber.Builders.ResponseModels
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.Customer_Number_Not_Valid.ToInt() },
                        RequestBody = BuildInvalidCustomerNumber()
                    }
                };

                return theoryData;
            }
        }

        #region PrivateMethods

        private static string BuildInvalidCustomerNumber()
        {
            return $@"
                 <com.fanap.business.customer.valueobjects.CustomerBlacklistVO>
                  <rsCode>CU_98</rsCode>
                  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                  <otherValues/>
                  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                </com.fanap.business.customer.valueobjects.CustomerBlacklistVO>";
        }

        #endregion
    }
}

