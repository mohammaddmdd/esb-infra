using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.FileOperationSummaryReport.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.FileOperationSummaryReport.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static string UnsuccessGeneralVOModel { get; }

        public static string UnsuccessDuplicateCodeModel { get; }

        public static string SuccessGeneralVOWithOtherValuesModel { get; }

        static ResponseModelBuilder()
        {
            UnsuccessGeneralVOModel = BuildUnsuccessGeneralVOModel();
            UnsuccessDuplicateCodeModel = BuildUnsuccessDuplicateCodeModel();
            SuccessGeneralVOWithOtherValuesModel = BuildValidWithOtherValuesModel();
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

        private static string BuildUnsuccessGeneralVOModel()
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
                          <rsCode>{ConstVariables.DuplicateCodeRsCode}</rsCode>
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