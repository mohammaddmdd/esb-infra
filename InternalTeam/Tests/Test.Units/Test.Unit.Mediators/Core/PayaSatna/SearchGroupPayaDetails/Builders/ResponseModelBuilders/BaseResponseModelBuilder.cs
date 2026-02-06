using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetails.Shared;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetails.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public static string ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static string BuildValidModel()
        {
            return $@"<com.fanap.business.ach.valueobjects.SearchACHReturnResult>
                          <achAsyncGroupCTServiceVO>
                              <com.fanap.business.ach.valueobjects.SearchAsyncGroupCTServiceVO>
                                  <endNew>{RandomGenerator.StringMaker.Get()}</endNew>
                                  <amount>{RandomGenerator.StringMaker.Get()}</amount>
                                  <accsheb>{RandomGenerator.StringMaker.Get()}</accsheb>
                                  <newFormatState>{RandomGenerator.StringMaker.Get()}</newFormatState>
                                  <transactionId>{RandomGenerator.StringMaker.Get()}</transactionId>
                                  <isSuccess>{RandomGenerator.StringMaker.Get()}</isSuccess>
                              </com.fanap.business.ach.valueobjects.SearchAsyncGroupCTServiceVO>
                          </achAsyncGroupCTServiceVO>
                          <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                          <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.GetNumeric(5)}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                      </com.fanap.business.ach.valueobjects.SearchACHReturnResult>";
        }
    }
}