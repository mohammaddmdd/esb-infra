using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static string UnsuccessWrongUsernameOrPasswordModel { get; }

        public static string ValidUnsuccessResponseModel { get; }

        public static string ValidUnsuccessUnknownErrorModel { get; }

        public static string UnsuccessDuplicateCodeModel { get; }

        static ResponseModelBuilder()
        {
            UnsuccessWrongUsernameOrPasswordModel = BuildUnsuccessWrongUsernameOrPasswordModel();
            ValidUnsuccessResponseModel = BuildUnsuccsessResponseModel();
            ValidUnsuccessUnknownErrorModel = BuildUnsuccsessUnknownErrorModel();
            UnsuccessDuplicateCodeModel = BuildUnsuccsessDuplicateCodeModel();
        }

        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessBaseNullModel())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> OtherValuesNullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildValidWithOtherValuesModel()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildOtherValuesWithNullItemModel())
                };

                return theoryData;
            }
        }

        private static string BuildUnsuccessWrongUsernameOrPasswordModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                          <rsCode>{CoreRsCodes.WrongUsernameOrPassword}</rsCode>
                          <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                          <otherValues/>
                          <errorMessage>""کلمه کاربری یا رمز عبور اشتباه است.""</errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                      </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private static string BuildUnsuccsessResponseModel()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>
                        <rsCode>{CoreRsCodes.InvalidDateFormat}</rsCode>
                        <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                        <otherValues/>
                        <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                        <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                        <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                        <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                    </com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>";
        }

        private static string BuildUnsuccsessUnknownErrorModel()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>
                        <rsCode>{RandomGenerator.StringMaker.Get()}</rsCode>
                        <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                        <otherValues/>
                        <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                        <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                        <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                        <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                    </com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>";
        }

        private static string BuildUnsuccsessDuplicateCodeModel()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>
                        <rsCode>{CoreRsCodes.DuplicateCode}</rsCode>
                        <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                        <otherValues/>
                        <errorMessage>{ConstVariables.DuplicateMessage}</errorMessage>
                        <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                        <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                        <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                    </com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>";
        }
        private static string BuildValidWithOtherValuesModel()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>
                        <identifier>{RandomGenerator.StringMaker.Get()}</identifier>
                        <fileStatus>{RandomGenerator.StringMaker.Get()}</fileStatus>
                        <startDateTime>{RandomGenerator.StringMaker.Get()}</startDateTime>
                        <fileErrorContent>{RandomGenerator.StringMaker.GetBase64String()}</fileErrorContent>
                        <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                        <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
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
                    </com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>";
        }

        private static string BuildOtherValuesWithNullItemModel()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>
                        <identifier>{RandomGenerator.StringMaker.Get()}</identifier>
                        <fileStatus>{RandomGenerator.StringMaker.Get()}</fileStatus>
                        <startDateTime>{RandomGenerator.StringMaker.Get()}</startDateTime>
                        <fileErrorContent>{RandomGenerator.StringMaker.GetBase64String()}</fileErrorContent>
                        <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                        <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                        <otherValues>
                                <entry/>
                        </otherValues>
                        <errorMessage></errorMessage>
                        <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                        <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                        <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                    </com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>";
        }
    }
}
