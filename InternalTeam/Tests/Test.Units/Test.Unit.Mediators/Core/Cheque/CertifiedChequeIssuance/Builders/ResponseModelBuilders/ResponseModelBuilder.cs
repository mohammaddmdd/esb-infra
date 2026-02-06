using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Cheque.CertifiedChequeIssuance.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.CertifiedChequeIssuance.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static string UnsuccessCoreExceptionModel { get; }

        public static string UnsuccessDuplicateCodeModel { get; }

        public static string ValidWithOtherValuesModel { get; }

        static ResponseModelBuilder()
        {
            UnsuccessCoreExceptionModel = BuildUnsuccessCoreExceptionModel();
            UnsuccessDuplicateCodeModel = BuildUnsuccessDuplicateCodeModel();
            ValidWithOtherValuesModel = BuildValidWithOtherValuesModel();
        }

        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessFullNullModel())
                };

                return theoryData;
            }
        }

        private static string BuildUnsuccessCoreExceptionModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                          <rsCode>{CoreRsCodes.CoreException}</rsCode>
                          <transactionCode>""-1""</transactionCode>
                          <otherValues/>
                          <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                      </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private static string BuildUnsuccessDuplicateCodeModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                          <rsCode>{ConstVariables.DuplicateCode}</rsCode>
                          <transactionCode>""-1""</transactionCode>
                          <otherValues/>
                          <errorMessage>{ConstVariables.DuplicateMessage}</errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                      </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private static string BuildValidWithOtherValuesModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                          <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                          <transactionCode>""-1""</transactionCode>
                          <otherValues>
                            <entry>
                                <string>{RandomGenerator.StringMaker.Get()}</string>
                                <null>{RandomGenerator.StringMaker.Get()}</null>
                            </entry>
                          </otherValues>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                      </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
    }
}