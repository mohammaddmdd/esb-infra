using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetails.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetails.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static string ValidFailedModel { get; }

        public static string ValidWithOtherValuesModel { get; }

        static ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
            ValidWithOtherValuesModel = BuildValidWithOtherValuesModel();
        }

        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.UnknownError.ToSafeInt() }, BuildFailedModel()),
                    InputTest.Set(new [] {  RsCodeResource.RedisError.ToSafeInt() }, BuildFailedNullAchAsyncGroupCTServiceVOModel()),
                    InputTest.Set(new [] {  RsCodeResource.RedisError.ToSafeInt() }, BuildFailedEmptySearchAsyncGroupCTServiceVOModel())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> RecordNotFound
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.RecordNotFoundGeneral.ToSafeInt() }, BuildNullachAsyncGroupCTServiceVOModel()),
                    InputTest.Set(new [] {  RsCodeResource.RecordNotFoundGeneral.ToSafeInt() }, BuildSuccessNullSearchAsyncGroupCTServiceVOModel())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessEmptySearchAsyncGroupCTServiceVOListModel())
                };

                return theoryData;
            }
        }

        private static string BuildFailedModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                          <rsCode>{CoreRsCodes.InvalidTransactionDate}</rsCode>
                          <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
                          <otherValues/>
                          <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.GetNumeric(5)}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                      </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private static string BuildFailedNullAchAsyncGroupCTServiceVOModel()
        {
            return $@"<com.fanap.business.ach.valueobjects.SearchACHReturnResult>
                          <achAsyncGroupCTServiceVO/>
                          <rsCode>{CoreRsCodes.RedisError}</rsCode>
                          <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.GetNumeric(5)}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                      </com.fanap.business.ach.valueobjects.SearchACHReturnResult>";
        }

        private static string BuildFailedEmptySearchAsyncGroupCTServiceVOModel()
        {
            return $@"<com.fanap.business.ach.valueobjects.SearchACHReturnResult>
                          <achAsyncGroupCTServiceVO>
                              <com.fanap.business.ach.valueobjects.SearchAsyncGroupCTServiceVO/>
                          </achAsyncGroupCTServiceVO>
                          <rsCode>{CoreRsCodes.RedisError}</rsCode>
                          <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.GetNumeric(5)}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                      </com.fanap.business.ach.valueobjects.SearchACHReturnResult>";
        }

        private static string BuildNullachAsyncGroupCTServiceVOModel()
        {
            return $@"<com.fanap.business.ach.valueobjects.SearchACHReturnResult>
                          <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                          <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.GetNumeric(5)}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                      </com.fanap.business.ach.valueobjects.SearchACHReturnResult>";
        }

        private static string BuildSuccessNullSearchAsyncGroupCTServiceVOModel()
        {
            return $@"<com.fanap.business.ach.valueobjects.SearchACHReturnResult>
                          <achAsyncGroupCTServiceVO/>
                          <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                          <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.GetNumeric(5)}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                      </com.fanap.business.ach.valueobjects.SearchACHReturnResult>";
        }

        private static string BuildSuccessEmptySearchAsyncGroupCTServiceVOListModel()
        {
            return $@"<com.fanap.business.ach.valueobjects.SearchACHReturnResult>
                          <achAsyncGroupCTServiceVO>
                              <com.fanap.business.ach.valueobjects.SearchAsyncGroupCTServiceVO>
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

        private static string BuildValidWithOtherValuesModel()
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
						<otherValues>
							<entry>
								<string>{RandomGenerator.StringMaker.Get()}</string>
								<null>{RandomGenerator.StringMaker.Get()}</null>
							</entry>
						</otherValues>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.GetNumeric(5)}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                      </com.fanap.business.ach.valueobjects.SearchACHReturnResult>";
        }
    }
}