using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.IssueIlcCreditService.Shared;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.IssueIlcCreditService.Builders.ResponseModelBuilders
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
            return $@"<list>
                          <com.fanap.business.lc.valueobjects.ilccredit.IssueCreditVO>
                          <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                          <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
                          <otherValues/>
                          <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                        </com.fanap.business.lc.valueobjects.ilccredit.IssueCreditVO>
                    </list>";
        }

        protected static string BuildSuccessBaseNullModel()
        {
            return $@"<list>
                      <com.fanap.business.lc.valueobjects.ilccredit.IssueCreditVO>
                      <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                      </com.fanap.business.lc.valueobjects.ilccredit.IssueCreditVO>
                    </list>";
        }

        protected static string BuildUnSuccessBaseNullModel()
        {
            return $@"<list>
                      <com.fanap.business.lc.valueobjects.ilccredit.IssueCreditVO>
                      <rsCode>{CoreRsCodes.InvalidCreditNumber}</rsCode>
                      </com.fanap.business.lc.valueobjects.ilccredit.IssueCreditVO>
                    </list>";
        }
    }
}

