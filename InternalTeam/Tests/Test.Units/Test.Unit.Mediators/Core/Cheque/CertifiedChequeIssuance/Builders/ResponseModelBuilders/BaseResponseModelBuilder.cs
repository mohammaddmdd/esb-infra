using Test.Unit.Mediators.Core.Cheque.CertifiedChequeIssuance.Shared;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.Cheque.CertifiedChequeIssuance.Builders.ResponseModelBuilders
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
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                          <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                          <transactionCode>""-1""</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                      </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        protected static string BuildSuccessFullNullModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                          <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                      </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
    }
}