using Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile.Shared;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile.Builders.ResponseModelBuilders
{

    public abstract class BaseResponseModelBuilder
    {
        public static string SuccessModel { get; set; }

        static BaseResponseModelBuilder()
        {
            SuccessModel = BuildSuccessModel();
        }

        private static string BuildSuccessModel()
        {
            return $@"<com.fanap.business.loan.valueobjects.uivo.file.ExtendApproveLoanFileVO>
                      <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                      <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
                      <otherValues/>
                      <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                      <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                      <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                      <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                    </com.fanap.business.loan.valueobjects.uivo.file.ExtendApproveLoanFileVO>";
        }

        protected static string BuildSuccessBaseNullModel()
        {
            return $@"<com.fanap.business.loan.valueobjects.uivo.file.ExtendApproveLoanFileVO>
                      <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                      <transactionCode></transactionCode>
                      <otherValues/>
                      <errorMessage></errorMessage>
                      <responseTimeMillis></responseTimeMillis>
                      <requestDateTime></requestDateTime>
                      <responseDateTime></responseDateTime>
                    </com.fanap.business.loan.valueobjects.uivo.file.ExtendApproveLoanFileVO>";
        }

        protected static string BuildUnSuccessBaseNullModel()
        {
            return $@"<com.fanap.business.loan.valueobjects.uivo.file.ExtendApproveLoanFileVO>
                      <transactionCode></transactionCode>
                      <otherValues/>
                      <errorMessage></errorMessage>
                      <responseTimeMillis></responseTimeMillis>
                      <requestDateTime></requestDateTime>
                      <responseDateTime></responseDateTime>
                    </com.fanap.business.loan.valueobjects.uivo.file.ExtendApproveLoanFileVO>";
        }
    }
}

