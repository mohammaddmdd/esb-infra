using Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Shared;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Builders.ResponseModelBuilders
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
                        <com.fanap.business.lc.valueobjects.ilccredit.CompleteIlcCreditVO>
                            <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                            <transactionCode>""-1""</transactionCode>
                            <otherValues/>
                            <errorMessage></errorMessage>
                            <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                            <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                            <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                            <creditNumber>{RandomGenerator.StringMaker.Get()}</creditNumber>
                        </com.fanap.business.lc.valueobjects.ilccredit.CompleteIlcCreditVO>
                      </list>";
        }

        protected static string BuildSuccessFullNullModel()
        {
            return $@"<list>
                        <com.fanap.business.lc.valueobjects.ilccredit.CompleteIlcCreditVO>
                            <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                        </com.fanap.business.lc.valueobjects.ilccredit.CompleteIlcCreditVO>
                      </list>";
        }
    }
}